using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TemplateContext.Context;
using TemplateDomain.Interface;
using TemplateDomain.Mapper;
using TemplateDomain.Request;
using TemplateDomain.Response;

namespace TemplateAPI.Services;

public class ProdutoService(ILogger<ProdutoService> logger, TemplateDbContext db) : IProdutoService
{
    private readonly ILogger<ProdutoService> _logger = logger;
    private readonly TemplateDbContext _db = db;

    public async Task CriarProduto([FromBody] ProdutoRequest request, CancellationToken cancellationToken)
    {
        await _db.Produtos.AddAsync(request.ToEntity(), cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Produto criado: {Nome}", request.Nome);
    }

    public async Task<IEnumerable<ProdutoResponse>> ObterProdutos(CancellationToken cancellationToken)
    {
        var produtos = await _db.Produtos
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return produtos.Select(p => p.ToResponse());
    }
}
