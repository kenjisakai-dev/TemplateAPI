using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using TemplateAPI.Responses;
using TemplateDomain.Interface;
using TemplateDomain.Request;
using TemplateDomain.Response;

namespace TemplateAPI.Controllers;

[ApiController]
[Route("[controller]")]
[ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
public class ProdutoController(IProdutoService produtoService) : ControllerBase
{
    private readonly IProdutoService _produtoService = produtoService;

    [HttpPost(Name = "CriarProduto")]
    [ProducesResponseType(typeof(ProdutoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProdutoResponse>> CriarProduto(
        [FromBody] ProdutoRequest request,
        [FromServices] IValidator<ProdutoRequest> validator,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var produto = await _produtoService.CriarProduto(request, cancellationToken);
        return CreatedAtAction(nameof(ObterProdutoPorId), new { id = produto.Id }, produto);
    }

    [HttpGet("{id:int}", Name = "ObterProdutoPorId")]
    [ProducesResponseType(typeof(ProdutoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProdutoResponse>> ObterProdutoPorId(
        int id,
        CancellationToken cancellationToken)
    {
        var produto = await _produtoService.ObterProdutoPorId(id, cancellationToken);
        return produto is null ? NotFound() : Ok(produto);
    }

    [HttpGet(Name = "ObterProdutos")]
    [ProducesResponseType(typeof(IEnumerable<ProdutoResponse>), StatusCodes.Status200OK)]
    public async Task<IEnumerable<ProdutoResponse>> ObterProdutos(CancellationToken cancellationToken)
    {
        return await _produtoService.ObterProdutos(cancellationToken);
    }
}
