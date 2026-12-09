using ManutencaoWeb.Domain.Entities;
using ManutencaoWeb.Domain.Exceptions;
using ManutencaoWeb.Domain.Repositories;

namespace ManutencaoWeb.Application.Services;

public class EquipamentoService(IRepository<Equipamento> repository, IOrdemServicoRepository ordens)
{
    public Task<IReadOnlyList<Equipamento>> ListarAsync() => repository.ListarAsync();
    public async Task<Equipamento> BuscarAsync(int id) => await repository.BuscarAsync(id)
        ?? throw new NotFoundException("Equipamento não encontrado.");

    public async Task<Equipamento> CriarAsync(Equipamento equipamento)
    {
        Validar(equipamento);
        equipamento.Nome = equipamento.Nome.Trim();
        equipamento.Codigo = equipamento.Codigo.Trim();
        await repository.AdicionarAsync(equipamento);
        return equipamento;
    }
    public async Task AtualizarAsync(int id, Equipamento dados)
    {
        var equipamento = await BuscarAsync(id);
        Validar(dados);
        equipamento.Nome = dados.Nome.Trim();
        equipamento.Codigo = dados.Codigo.Trim();
        equipamento.DataAquisicao = dados.DataAquisicao;
        await repository.AtualizarAsync(equipamento);
    }
    public async Task ExcluirAsync(int id)
    {
        var equipamento = await BuscarAsync(id);
        if (await ordens.ExisteParaEquipamentoAsync(id))
            throw new BusinessException("Não é possível excluir um equipamento que possui ordens de serviço vinculadas.");
        await repository.ExcluirAsync(equipamento);
    }
    private static void Validar(Equipamento e)
    {
        if (string.IsNullOrWhiteSpace(e.Nome) || e.Nome.Length > 100)
            throw new BusinessException("Informe um nome de até 100 caracteres.");
        if (string.IsNullOrWhiteSpace(e.Codigo) || e.Codigo.Length > 30)
            throw new BusinessException("Informe um código de até 30 caracteres.");
        if (e.DataAquisicao == default || e.DataAquisicao > DateOnly.FromDateTime(DateTime.Today))
            throw new BusinessException("Informe uma data de aquisição válida, não futura.");
    }
}
