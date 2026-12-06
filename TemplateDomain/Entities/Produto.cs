namespace TemplateDomain.Entities;

public class Produto
{
    public int Id { get; set; }
    public required string Nome { get; set; }
    public decimal Valor { get; set; }
    public int Quantidade { get; set; }
}
