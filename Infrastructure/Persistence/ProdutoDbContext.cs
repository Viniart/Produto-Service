using Microsoft.EntityFrameworkCore;
using ProdutoService.Core.Entity;
using System.Diagnostics.CodeAnalysis;

namespace ProdutoService.Infrastructure.Persistence;

[ExcludeFromCodeCoverage]
public class ProdutoDbContext : DbContext
{
    public ProdutoDbContext(DbContextOptions<ProdutoDbContext> options) : base(options)
    {
    }

    public DbSet<Produto> Produtos => Set<Produto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Produto>(entity =>
        {
            entity.ToTable("Produtos");

            entity.HasKey(p => p.Id);

            entity.Property(p => p.Nome)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(p => p.Descricao)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(p => p.Preco)
                .IsRequired()
                .HasColumnType("decimal(10,2)");

            entity.Property(p => p.Categoria)
                .IsRequired()
                .HasConversion<int>();

            entity.Property(p => p.ImagemUrl)
                .HasMaxLength(500);

            entity.Property(p => p.IsAtivo)
                .IsRequired()
                .HasDefaultValue(true);

            entity.Property(p => p.DataCriacao)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            entity.Property(p => p.DataAtualizacao)
                .IsRequired();

            // Índices
            entity.HasIndex(p => p.Categoria)
                .HasDatabaseName("IX_Produtos_Categoria");

            entity.HasIndex(p => p.IsAtivo)
                .HasDatabaseName("IX_Produtos_IsAtivo");

            entity.HasIndex(p => new { p.Categoria, p.IsAtivo })
                .HasDatabaseName("IX_Produtos_Categoria_IsAtivo");
        });
    }
}
