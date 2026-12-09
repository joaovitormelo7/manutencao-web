using ManutencaoWeb.Domain.Entities;
using ManutencaoWeb.Domain.Exceptions;
using ManutencaoWeb.Domain.Repositories;

namespace ManutencaoWeb.Application.Services;

public class OrdemServicoService(IOrdemServicoRepository repository, IRepository<Equipamento> equipamentos)
{
    public Task<IReadOnlyList<OrdemServico>> ListarAsync() => repository.ListarAsync();
    public async Task<OrdemServico> BuscarAsync(int id) => await repository.BuscarAsync(id)
        ?? throw new NotFoundException("Ordem de serviço não encontrada.");
    public async Task<OrdemServico> CriarAsync(OrdemServico ordem)
    {
        var equipamento = await ValidarAsync(ordem);
        ordem.Equipamento = equipamento;
        ordem.Descricao = ordem.Descricao.Trim();
        await repository.AdicionarAsync(ordem);
        return ordem;
    }
    public async Task AtualizarAsync(int id, OrdemServico dados)
    {
        var ordem = await BuscarAsync(id);
        var equipamento = await ValidarAsync(dados);
        ordem.EquipamentoId = dados.EquipamentoId;
        ordem.Equipamento = equipamento;
        ordem.Descricao = dados.Descricao.Trim();
        ordem.DataAbertura = dados.DataAbertura;
        ordem.Valor = dados.Valor;
        await repository.AtualizarAsync(ordem);
    }
    public async Task ExcluirAsync(int id) => await repository.ExcluirAsync(await BuscarAsync(id));
    private async Task<Equipamento> ValidarAsync(OrdemServico ordem)
    {
        if (string.IsNullOrWhiteSpace(ordem.Descricao) || ordem.Descricao.Length > 250)
            throw new BusinessException("Informe uma descrição de até 250 caracteres.");
        if (ordem.Valor < 0 || ordem.Valor > 9999999999.99m || decimal.Round(ordem.Valor, 2) != ordem.Valor)
            throw new BusinessException("O valor deve ser não negativo, ter até duas casas decimais e caber no limite permitido.");
        var equipamento = await equipamentos.BuscarAsync(ordem.EquipamentoId)
            ?? throw new BusinessException("Selecione um equipamento existente.");
        if (ordem.DataAbertura == default || ordem.DataAbertura > DateOnly.FromDateTime(DateTime.Today))
            throw new BusinessException("Informe uma data de abertura válida, não futura.");
        return equipamento;
    }
}
