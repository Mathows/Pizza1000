using Pizza1000.Core.Enums;
using Pizza1000.Core.Exceptions;
using Pizza1000.Core.Validations;

namespace Pizza1000.Core.Entities;

public class Pizza
{
    public int Id { get; private set; }
    public string Sabor { get; private set; }
    public decimal Preco { get; private set; }
    public string Descricao { get; private set; }
    public Categoria Categoria { get; private set; }
    public int CategoriaId { get; private set; }
    public string Ingredientes { get; private set; }
    public string Capa { get; private set; }


    public Pizza(string sabor, decimal preco, string descricao, Categoria categoria, string ingredientes, string capa)
    {
        Sabor = Verificar.TextoObrigatorio(sabor, ErrorMessage.Sabor);
        Preco = Verificar.PrecoMaiorQueZero(preco, ErrorMessage.Preco);
        Descricao = Verificar.TextoObrigatorio(descricao, ErrorMessage.Descricao);
        Ingredientes = Verificar.TextoObrigatorio(ingredientes, ErrorMessage.Ingredientes);
        Capa = Verificar.TextoObrigatorio(capa, ErrorMessage.Capa);


        if (categoria is null)
            throw new DominioException(ErrorMessage.Categoria);

        Categoria = categoria;
        CategoriaId = categoria.Id;
    }

    public decimal CalcularPreco(Tamanho tamanho)
    {
        return tamanho switch
        {
            Tamanho.Pequena => Preco,
            Tamanho.Media => Preco + 15m,
            Tamanho.Grande => Preco + 25m,

            _ => throw new DominioException(ErrorMessage.TamanhoInvalido)
        };         
    }
}
