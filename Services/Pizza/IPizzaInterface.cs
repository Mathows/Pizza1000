using Pizzaria1000.DTOs;
using Pizzaria1000.Models;

namespace Pizzaria1000.Services.Pizza;

public interface IPizzaInterface
{
    Task<PizzaModel> CriarPizza(PizzaCriacaoDto pizzaCiracaoDto, IFormFile foto);
    Task<List<PizzaModel>> GetPizzas();
    Task<PizzaModel> GetPizzaPorId(int id);
    Task<PizzaModel> EditarPizza(PizzaModel pizza, IFormFile? foto);
    Task<PizzaModel> RemoverPizza(int id);
    Task<List<PizzaModel>> GetPizzasFiltro(string? pesquisar);
}
