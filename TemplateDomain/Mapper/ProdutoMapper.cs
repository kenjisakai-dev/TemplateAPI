using TemplateDomain.Entities;
using TemplateDomain.Request;
using TemplateDomain.Response;

namespace TemplateDomain.Mapper;

public static class ProdutoMapper
{
    public static Produto ToEntity(this ProdutoRequest request) => new()
    {
        Nome = request.Nome,
        Valor = request.Valor,
        Quantidade = request.Quantidade
    };

    public static ProdutoResponse ToResponse(this Produto produto) => new(
        produto.Id,
        produto.Nome,
        produto.Valor,
        produto.Quantidade);
}