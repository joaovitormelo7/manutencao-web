using ManutencaoWeb.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
namespace ManutencaoWeb.Infrastructure.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261209000000_InitialCreate")]
partial class InitialCreate
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "8.0.11")
            .HasAnnotation("Relational:MaxIdentifierLength", 63);
        NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);
        modelBuilder.Entity("ManutencaoWeb.Domain.Entities.Equipamento", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("integer");
            NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("Id"));
            b.Property<string>("Codigo").IsRequired().HasMaxLength(30).HasColumnType("character varying(30)");
            b.Property<DateOnly>("DataAquisicao").HasColumnType("date");
            b.Property<string>("Nome").IsRequired().HasMaxLength(100).HasColumnType("character varying(100)");
            b.HasKey("Id");
            b.ToTable("Equipamentos");
        });
        modelBuilder.Entity("ManutencaoWeb.Domain.Entities.OrdemServico", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("integer");
            NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("Id"));
            b.Property<DateOnly>("DataAbertura").HasColumnType("date");
            b.Property<string>("Descricao").IsRequired().HasMaxLength(250).HasColumnType("character varying(250)");
            b.Property<int>("EquipamentoId").HasColumnType("integer");
            b.Property<decimal>("Valor").HasPrecision(12, 2).HasColumnType("numeric(12,2)");
            b.HasKey("Id");
            b.HasIndex("EquipamentoId");
            b.ToTable("OrdensServico");
        });
        modelBuilder.Entity("ManutencaoWeb.Domain.Entities.OrdemServico", b =>
        {
            b.HasOne("ManutencaoWeb.Domain.Entities.Equipamento", "Equipamento")
                .WithMany("OrdensServico").HasForeignKey("EquipamentoId")
                .OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.Navigation("Equipamento");
        });
        modelBuilder.Entity("ManutencaoWeb.Domain.Entities.Equipamento", b => b.Navigation("OrdensServico"));
    }
}
