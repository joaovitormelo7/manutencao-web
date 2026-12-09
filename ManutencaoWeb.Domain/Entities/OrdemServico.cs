namespace ManutencaoWeb.Domain.Entities;

public class OrdemServico
{
    public int Id { get; set; }
    public int EquipamentoId { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public DateOnly DataAbertura { get; set; }
    public decimal Valor { get; set; }
    public Equipamento? Equipamento { get; set; }
}
