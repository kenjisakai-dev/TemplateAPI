using TemplateDomain.Enums;

namespace TemplateDomain.Entities;

public class Venda
{
    public int Id { get; set; }
    public int ProdutoId { get; set; }
    public int Quantidade { get; set; }
    public decimal ValorUnitario { get; set; }
    public VendaStatus Status { get; set; }
    public string? MotivoCancelamento { get; set; }
    public DateTime DataVenda { get; set; }
}
