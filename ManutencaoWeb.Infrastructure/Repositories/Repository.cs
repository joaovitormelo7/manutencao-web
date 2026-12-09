using ManutencaoWeb.Domain.Repositories;
using ManutencaoWeb.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ManutencaoWeb.Infrastructure.Repositories;

public class Repository<T>(AppDbContext context) : IRepository<T> where T : class
{
    protected AppDbContext Context { get; } = context;
    protected DbSet<T> Set => Context.Set<T>();
    public virtual async Task<IReadOnlyList<T>> ListarAsync() => await Set.AsNoTracking().ToListAsync();
    public virtual Task<T?> BuscarAsync(int id) => Set.FindAsync(id).AsTask();
    public async Task AdicionarAsync(T entidade)
    {
        Set.Add(entidade);
        await Context.SaveChangesAsync();
    }
    public async Task AtualizarAsync(T entidade)
    {
        Set.Update(entidade);
        await Context.SaveChangesAsync();
    }
    public async Task ExcluirAsync(T entidade)
    {
        Set.Remove(entidade);
        await Context.SaveChangesAsync();
    }
}
