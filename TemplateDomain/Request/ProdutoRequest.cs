using System.ComponentModel.DataAnnotations;

namespace TemplateDomain.Request;

/// <summary>Dados para criação de um produto.</summary>
public sealed record ProdutoRequest
{
    [Required(ErrorMessage = "O nome do produto é obrigatório.")]
    [StringLength(255, ErrorMessage = "O nome do produto não pode exceder 255 caracteres.")]
    public required string Nome { get; init; }

    [Range(typeof(decimal), "0", "999999.99", ErrorMessage = "O valor do produto deve ser válido e estar entre 0 e 999999.99.")]
    public required decimal Valor { get; init; }

    [Range(0, int.MaxValue, ErrorMessage = "A quantidade do produto deve ser um número inteiro não negativo.")]
    public required int Quantidade { get; init; }
}
