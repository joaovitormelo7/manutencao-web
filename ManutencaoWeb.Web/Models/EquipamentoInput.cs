using System.ComponentModel.DataAnnotations;
using ManutencaoWeb.Domain.Entities;

namespace ManutencaoWeb.Web.Models;

public class EquipamentoInput
{
    [Required(ErrorMessage = "Informe o nome."), StringLength(100)]
    public string Nome { get; set; } = "";
    [Required(ErrorMessage = "Informe o código."), StringLength(30), Display(Name = "Código")]
    public string Codigo { get; set; } = "";
    [Required, DataType(DataType.Date), Display(Name = "Data de aquisição")]
    public DateOnly? DataAquisicao { get; set; }
    public Equipamento ToEntity() => new() { Nome = Nome, Codigo = Codigo, DataAquisicao = DataAquisicao ?? default };
    public static EquipamentoInput From(Equipamento e) => new() { Nome = e.Nome, Codigo = e.Codigo, DataAquisicao = e.DataAquisicao };
}
