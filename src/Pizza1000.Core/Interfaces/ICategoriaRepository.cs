using Pizza1000.Core.Entities;

namespace Pizza1000.Core.Interfaces;

public interface ICategoriaRepository
{
    Task<List<Categoria>> ListarAsync();
    Task<Categoria?> BuscarPorIdAsync(int id);
    Task<Categoria?> BuscarPorNomeAsync(string? nome);
}
