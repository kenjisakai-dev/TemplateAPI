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

    public async Task<ProdutoResponse> CriarProduto(ProdutoRequest request, CancellationToken cancellationToken)
    {
        var produto = request.ToEntity();
        await _db.Produtos.AddAsync(produto, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Produto criado: {Nome}", request.Nome);
        return produto.ToResponse();
    }

    public async Task<ProdutoResponse?> ObterProdutoPorId(int id, CancellationToken cancellationToken)
    {
        var produto = await _db.Produtos
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        return produto?.ToResponse();
    }

    public async Task<IEnumerable<ProdutoResponse>> ObterProdutos(CancellationToken cancellationToken)
    {
        var produtos = await _db.Produtos
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return produtos.Select(p => p.ToResponse());
    }
}
