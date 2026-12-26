using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Pizza1000.Core.Entities;
using Pizza1000.Core.Interfaces;

namespace Pizza1000.Api.Data;

public class PizzaRepository : IPizzaRepository
{
    private readonly AppDbContext _context;

    public PizzaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Pizza>> ListarAsync(string? pesquisar = null)
    {
        var pizzas = await _context.Pizzas.AsNoTracking().Include(p => p.Categoria).OrderBy(p => p.Id).ToListAsync();

        if (string.IsNullOrWhiteSpace(pesquisar))
            return pizzas;

        // O cardápio é pequeno: filtrar em memória permite ignorar acentos em qualquer banco
        return pizzas.Where(p => Contem($"{p.Sabor} {p.Descricao} {p.Ingredientes} {p.Categoria.Nome}", pesquisar.Trim())).ToList();
    }

    public Task<Pizza?> BuscarPorIdAsync(int id)
    {
        return _context.Pizzas.Include(p => p.Categoria).FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task AdicionarAsync(Pizza pizza)
    {
        _context.Pizzas.Add(pizza);
        await _context.SaveChangesAsync();
    }

    public Task SalvarAsync()
    {
        return _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(Pizza pizza)
    {
        _context.Pizzas.Remove(pizza);
        await _context.SaveChangesAsync();
    }

    private static bool Contem(string texto, string termo)
    {
        const CompareOptions opcoes = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;
        return CultureInfo.InvariantCulture.CompareInfo.IndexOf(texto, termo, opcoes) >= 0;
    }
}
