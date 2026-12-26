using Pizza1000.Core.Entities;

namespace Pizza1000.Api.Dtos;

public record PizzaResponse(
    int Id,
    string Sabor,
    string Categoria,
    string Descricao,
    decimal Preco,
    string Capa,
    string Ingredientes)
{
    public static PizzaResponse De(Pizza pizza)
    {
        return new PizzaResponse(
            Id: pizza.Id,
            Sabor: pizza.Sabor,
            Categoria: pizza.Categoria.Nome,
            Descricao: pizza.Descricao,
            Preco: pizza.Preco,
            Capa: pizza.Capa,
            Ingredientes: pizza.Ingredientes);
    }
}
