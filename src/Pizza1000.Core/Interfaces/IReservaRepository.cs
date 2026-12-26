using Pizza1000.Core.Entities;

namespace Pizza1000.Core.Interfaces;

public interface IReservaRepository
{
    Task<List<Reserva>> ListarAsync(DateOnly? data = null);
    Task<Reserva?> BuscarPorIdAsync(int id);
    Task<HashSet<int>> MesasOcupadasAsync(DateOnly data, TimeOnly horario);
    Task<bool> CodigoExisteAsync(string codigo);

    // Lança ConflitoException se a mesa for ocupada por outra pessoa no mesmo instante
    Task AdicionarAsync(Reserva reserva);
    Task SalvarAsync();
}
