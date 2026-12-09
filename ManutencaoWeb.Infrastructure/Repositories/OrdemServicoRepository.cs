using ManutencaoWeb.Domain.Entities;
using ManutencaoWeb.Domain.Repositories;
using ManutencaoWeb.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ManutencaoWeb.Infrastructure.Repositories;

public class OrdemServicoRepository(AppDbContext context) : Repository<OrdemServico>(context), IOrdemServicoRepository
{
    public override async Task<IReadOnlyList<OrdemServico>> ListarAsync() =>
        await Set.AsNoTracking().Include(x => x.Equipamento).OrderByDescending(x => x.Id).ToListAsync();

    public override Task<OrdemServico?> BuscarAsync(int id) =>
        Set.Include(x => x.Equipamento).FirstOrDefaultAsync(x => x.Id == id);

    public Task<bool> ExisteParaEquipamentoAsync(int equipamentoId) =>
        Set.AnyAsync(x => x.EquipamentoId == equipamentoId);
}
