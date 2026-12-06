using Microsoft.AspNetCore.Mvc;
using TemplateDomain.Interface;
using TemplateDomain.Request;
using TemplateDomain.Response;

namespace TemplateAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class ProdutoController(IProdutoService produtoService) : ControllerBase
{
    private readonly IProdutoService _produtoService = produtoService;

    [HttpPost(Name = "CriarProduto")]
    public async Task<IActionResult> CriarProduto([FromBody] ProdutoRequest request, CancellationToken cancellationToken)
    {
        await _produtoService.CriarProduto(request, cancellationToken);
        return Created();
    }

    [HttpGet(Name = "ObterProdutos")]
    public async Task<IEnumerable<ProdutoResponse>> ObterProdutos(CancellationToken cancellationToken)
    {
        return await _produtoService.ObterProdutos(cancellationToken);
    }
}
