using ManutencaoWeb.Domain.Entities;

namespace ManutencaoWeb.Domain.Repositories;

public interface IOrdemServicoRepository : IRepository<OrdemServico>
{
    Task<bool> ExisteParaEquipamentoAsync(int equipamentoId);
}
