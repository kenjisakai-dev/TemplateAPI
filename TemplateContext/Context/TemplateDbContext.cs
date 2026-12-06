using Microsoft.EntityFrameworkCore;
using TemplateDomain.Entities;

namespace TemplateContext.Context;

public class TemplateDbContext(DbContextOptions<TemplateDbContext> options) : DbContext(options)
{
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Venda> Vendas => Set<Venda>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Produto>(entity =>
        {
            entity.ToTable("PRODUTO");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(255).HasColumnName("NOME");
            entity.Property(e => e.Valor).HasPrecision(18, 2).HasColumnName("VALOR");
            entity.Property(e => e.Quantidade).HasColumnName("QUANTIDADE");
        });

        modelBuilder.Entity<Venda>(entity =>
        {
            entity.ToTable("VENDA");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ProdutoId).HasColumnName("PRODUTO_ID");
            entity.Property(e => e.Quantidade).HasColumnName("QUANTIDADE");
            entity.Property(e => e.ValorUnitario).HasPrecision(18, 2).HasColumnName("VALOR_UNITARIO");
            entity.Property(e => e.Status).HasColumnName("STATUS");
            entity.Property(e => e.MotivoCancelamento).HasMaxLength(255).HasColumnName("MOTIVO_CANCELAMENTO");
            entity.Property(e => e.DataVenda).HasColumnName("DATA_VENDA");

            entity.HasOne<Produto>()
                .WithMany()
                .HasForeignKey(e => e.ProdutoId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
