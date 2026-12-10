namespace TemplateDomain.Request;

/// <summary>Dados para criação de um produto.</summary>
public sealed record ProdutoRequest
{
    public required string Nome { get; init; }
    public required decimal Valor { get; init; }
    public required int Quantidade { get; init; }
}
