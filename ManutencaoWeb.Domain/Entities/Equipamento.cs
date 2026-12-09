namespace ManutencaoWeb.Domain.Entities;

public class Equipamento
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public DateOnly DataAquisicao { get; set; }
    public ICollection<OrdemServico> OrdensServico { get; set; } = new List<OrdemServico>();
}
