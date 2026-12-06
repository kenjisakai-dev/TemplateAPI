namespace TemplateDomain.Response;

public record ProdutoResponse(
    int Id,
    string Nome,
    decimal Valor,
    int Quantidade);
