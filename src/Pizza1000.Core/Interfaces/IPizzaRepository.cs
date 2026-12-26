using Pizza1000.Core.Entities;

namespace Pizza1000.Core.Interfaces;

public interface IPizzaRepository
{
    Task<List<Pizza>> ListarAsync(string? pesquisar = null);
    Task<Pizza?> BuscarPorIdAsync(int id);
    Task AdicionarAsync(Pizza pizza);
    Task SalvarAsync();
    Task RemoverAsync(Pizza pizza);
}
