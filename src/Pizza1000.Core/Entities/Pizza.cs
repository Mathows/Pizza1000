using System.Diagnostics.CodeAnalysis;
using Pizza1000.Core.Enums;
using Pizza1000.Core.Exceptions;
using Pizza1000.Core.Validations;

namespace Pizza1000.Core.Entities;

public class Pizza
{
    public const int SaborMaximo = 100;
    public const int DescricaoMaxima = 500;
    public const int IngredientesMaximo = 500;
    public const int CapaMaxima = 200;

    public int Id { get; private set; }
    public string Sabor { get; private set; }
    public decimal Preco { get; private set; }
    public string Descricao { get; private set; }
    public Categoria Categoria { get; private set; }
    public int CategoriaId { get; private set; }
    public string Ingredientes { get; private set; }
    public string Capa { get; private set; }

    public Pizza(string? sabor, decimal preco, string? descricao, Categoria? categoria, string? ingredientes, string? capa)
    {
        Atualizar(sabor, preco, descricao, categoria, ingredientes, capa);
    }

    // Usado só pelo EF Core para montar o objeto com o que veio do banco
    private Pizza()
    {
        Sabor = Descricao = Ingredientes = Capa = string.Empty;
        Categoria = null!;
    }

    // Criar e editar passam pelas mesmas regras
    [MemberNotNull(nameof(Sabor), nameof(Descricao), nameof(Categoria), nameof(Ingredientes), nameof(Capa))]
    public void Atualizar(string? sabor, decimal preco, string? descricao, Categoria? categoria, string? ingredientes, string? capa)
    {
        var novoSabor = Verificar.TextoObrigatorio(sabor, ErrorMessage.Sabor, SaborMaximo);
        var novoPreco = Verificar.PrecoMaiorQueZero(preco, ErrorMessage.Preco);
        var novaDescricao = Verificar.TextoObrigatorio(descricao, ErrorMessage.Descricao, DescricaoMaxima);
        var novosIngredientes = Verificar.TextoObrigatorio(ingredientes, ErrorMessage.Ingredientes, IngredientesMaximo);
        var novaCapa = Verificar.TextoObrigatorio(capa, ErrorMessage.Capa, CapaMaxima);

        if (categoria is null)
            throw new DominioException(ErrorMessage.Categoria);

        // Só altera depois que tudo foi validado, para nunca deixar a pizza pela metade
        Sabor = novoSabor;
        Preco = novoPreco;
        Descricao = novaDescricao;
        Ingredientes = novosIngredientes;
        Capa = novaCapa;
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
