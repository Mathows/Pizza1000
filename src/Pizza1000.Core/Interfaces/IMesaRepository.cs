using Pizza1000.Core.Entities;

namespace Pizza1000.Core.Interfaces;

public interface IMesaRepository
{
    Task<List<Mesa>> ListarAsync();
    Task<Mesa?> BuscarPorIdAsync(int id);
}
