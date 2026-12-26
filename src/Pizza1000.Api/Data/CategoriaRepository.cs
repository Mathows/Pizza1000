using Microsoft.EntityFrameworkCore;
using Pizza1000.Core.Entities;
using Pizza1000.Core.Interfaces;

namespace Pizza1000.Api.Data;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly AppDbContext _context;

    public CategoriaRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Categoria>> ListarAsync()
    {
        return _context.Categorias.AsNoTracking().OrderBy(c => c.Id).ToListAsync();
    }

    public Task<Categoria?> BuscarPorIdAsync(int id)
    {
        return _context.Categorias.FirstOrDefaultAsync(c => c.Id == id);
    }

    public Task<Categoria?> BuscarPorNomeAsync(string? nome)
    {
        var procurado = (nome ?? string.Empty).Trim();
        return _context.Categorias.FirstOrDefaultAsync(c => c.Nome == procurado);
    }
}
