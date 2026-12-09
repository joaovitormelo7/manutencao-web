namespace ManutencaoWeb.Domain.Repositories;

public interface IRepository<T> where T : class
{
    Task<IReadOnlyList<T>> ListarAsync();
    Task<T?> BuscarAsync(int id);
    Task AdicionarAsync(T entidade);
    Task AtualizarAsync(T entidade);
    Task ExcluirAsync(T entidade);
}
