using ManutencaoWeb.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ManutencaoWeb.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Equipamento> Equipamentos => Set<Equipamento>();
    public DbSet<OrdemServico> OrdensServico => Set<OrdemServico>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Equipamento>(e =>
        {
            e.ToTable("Equipamentos");
            e.HasKey(x => x.Id);
            e.Property(x => x.Nome).IsRequired().HasMaxLength(100);
            e.Property(x => x.Codigo).IsRequired().HasMaxLength(30);
            e.Property(x => x.DataAquisicao).HasColumnType("date");
        });
        modelBuilder.Entity<OrdemServico>(e =>
        {
            e.ToTable("OrdensServico");
            e.HasKey(x => x.Id);
            e.Property(x => x.Descricao).IsRequired().HasMaxLength(250);
            e.Property(x => x.DataAbertura).HasColumnType("date");
            e.Property(x => x.Valor).HasPrecision(12, 2);
            e.HasOne(x => x.Equipamento).WithMany(x => x.OrdensServico)
                .HasForeignKey(x => x.EquipamentoId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
