using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable
namespace ManutencaoWeb.Infrastructure.Migrations;

public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Equipamentos",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Codigo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                DataAquisicao = table.Column<DateOnly>(type: "date", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Equipamentos", x => x.Id));

        migrationBuilder.CreateTable(
            name: "OrdensServico",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                EquipamentoId = table.Column<int>(type: "integer", nullable: false),
                Descricao = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                DataAbertura = table.Column<DateOnly>(type: "date", nullable: false),
                Valor = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrdensServico", x => x.Id);
                table.ForeignKey("FK_OrdensServico_Equipamentos_EquipamentoId", x => x.EquipamentoId,
                    "Equipamentos", "Id", onDelete: ReferentialAction.Restrict);
            });
        migrationBuilder.CreateIndex("IX_OrdensServico_EquipamentoId", "OrdensServico", "EquipamentoId");
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("OrdensServico");
        migrationBuilder.DropTable("Equipamentos");
    }
}
