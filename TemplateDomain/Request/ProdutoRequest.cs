namespace TemplateDomain.Request;

public record ProdutoRequest(
    string Nome,
    decimal Valor,
    int Quantidade);
