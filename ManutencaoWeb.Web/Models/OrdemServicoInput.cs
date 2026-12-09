using System.ComponentModel.DataAnnotations;
using ManutencaoWeb.Domain.Entities;

namespace ManutencaoWeb.Web.Models;

public class OrdemServicoInput
{
    [Range(1, int.MaxValue, ErrorMessage = "Selecione um equipamento."), Display(Name = "Equipamento")]
    public int EquipamentoId { get; set; }
    [Required(ErrorMessage = "Informe a descrição."), StringLength(250), Display(Name = "Descrição")]
    public string Descricao { get; set; } = "";
    [Required, DataType(DataType.Date), Display(Name = "Data de abertura")]
    public DateOnly? DataAbertura { get; set; }
    [Required, Display(Name = "Valor (R$)")]
    public decimal? Valor { get; set; }
    public OrdemServico ToEntity() => new() { EquipamentoId = EquipamentoId, Descricao = Descricao, DataAbertura = DataAbertura ?? default, Valor = Valor ?? 0 };
    public static OrdemServicoInput From(OrdemServico o) => new() { EquipamentoId = o.EquipamentoId, Descricao = o.Descricao, DataAbertura = o.DataAbertura, Valor = o.Valor };
}

public record OrdemServicoOutput(int Id, int EquipamentoId, string EquipamentoNome, string Descricao, DateOnly DataAbertura, decimal Valor)
{
    public static OrdemServicoOutput From(OrdemServico o) => new(o.Id, o.EquipamentoId, o.Equipamento?.Nome ?? "", o.Descricao, o.DataAbertura, o.Valor);
}
