using Microsoft.EntityFrameworkCore;
using Pizza1000.Core.Entities;
using Pizza1000.Core.Interfaces;

namespace Pizza1000.Api.Data;

public class MesaRepository : IMesaRepository
{
    private readonly AppDbContext _context;

    public MesaRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Mesa>> ListarAsync()
    {
        return _context.Mesas.AsNoTracking().OrderBy(m => m.Id).ToListAsync();
    }

    public Task<Mesa?> BuscarPorIdAsync(int id)
    {
        return _context.Mesas.FirstOrDefaultAsync(m => m.Id == id);
    }
}
