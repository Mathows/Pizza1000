using Microsoft.EntityFrameworkCore;
using Pizza1000.Core.Entities;
using Pizza1000.Core.Enums;
using Pizza1000.Core.Exceptions;
using Pizza1000.Core.Interfaces;
using Pizza1000.Core.Validations;

namespace Pizza1000.Api.Data;

public class ReservaRepository : IReservaRepository
{
    private readonly AppDbContext _context;

    public ReservaRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Reserva>> ListarAsync(DateOnly? data = null)
    {
        var consulta = _context.Reservas.AsNoTracking().Include(r => r.Mesa).AsQueryable();

        if (data is not null)
            consulta = consulta.Where(r => r.Data == data);

        return consulta.OrderBy(r => r.Data).ThenBy(r => r.Horario).ThenBy(r => r.MesaId).ToListAsync();
    }

    public Task<Reserva?> BuscarPorIdAsync(int id)
    {
        return _context.Reservas.Include(r => r.Mesa).FirstOrDefaultAsync(r => r.Id == id);
    }

    public Task<HashSet<int>> MesasOcupadasAsync(DateOnly data, TimeOnly horario)
    {
        return _context.Reservas
            .Where(r => r.Data == data && r.Horario == horario && r.Status != StatusReserva.Cancelada)
            .Select(r => r.MesaId)
            .ToHashSetAsync();
    }

    public Task<bool> CodigoExisteAsync(string codigo)
    {
        return _context.Reservas.AnyAsync(r => r.CodigoReserva == codigo);
    }

    public async Task AdicionarAsync(Reserva reserva)
    {
        _context.Reservas.Add(reserva);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            _context.Entry(reserva).State = EntityState.Detached;

            // O índice único recusou: alguém reservou a mesa entre a consulta e a gravação
            var ocupadas = await MesasOcupadasAsync(reserva.Data, reserva.Horario);
            if (ocupadas.Contains(reserva.MesaId))
                throw new ConflitoException(ErrorMessage.MesaOcupada);

            throw;
        }
    }

    public Task SalvarAsync()
    {
        return _context.SaveChangesAsync();
    }
}
