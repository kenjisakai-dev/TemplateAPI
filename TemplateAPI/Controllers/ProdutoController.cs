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
    [ProducesResponseType(typeof(ApiSuccessResponse<ProdutoResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiSuccessResponse<ProdutoResponse>>> CriarProduto(
        [FromBody] ProdutoRequest request,
        [FromServices] IValidator<ProdutoRequest> validator,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var produto = await _produtoService.CriarProduto(request, cancellationToken);
        return CreatedAtAction(
            nameof(ObterProdutoPorId),
            new { id = produto.Id },
            new ApiSuccessResponse<ProdutoResponse>(produto, StatusCodes.Status201Created));
    }

    [HttpGet("{id:int}", Name = "ObterProdutoPorId")]
    [ProducesResponseType(typeof(ApiSuccessResponse<ProdutoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiSuccessResponse<ProdutoResponse>>> ObterProdutoPorId(
        int id,
        CancellationToken cancellationToken)
    {
        var produto = await _produtoService.ObterProdutoPorId(id, cancellationToken);
        return produto is null
            ? NotFound()
            : Ok(new ApiSuccessResponse<ProdutoResponse>(produto, StatusCodes.Status200OK));
    }

    [HttpGet(Name = "ObterProdutos")]
    [ProducesResponseType(typeof(ApiSuccessResponse<IEnumerable<ProdutoResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiSuccessResponse<IEnumerable<ProdutoResponse>>>> ObterProdutos(CancellationToken cancellationToken)
    {
        var produtos = await _produtoService.ObterProdutos(cancellationToken);
        return Ok(new ApiSuccessResponse<IEnumerable<ProdutoResponse>>(produtos, StatusCodes.Status200OK));
    }
}
