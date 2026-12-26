using Pizza1000.Core.Entities;
using Pizza1000.Core.Enums;
using Pizza1000.Core.Exceptions;

namespace Pizza1000.Core.Tests;

public class PizzaTests
{
    private static readonly Categoria Classicas = new("Clássicas");

    private static Pizza CriarPizza(string? sabor = "Marguerita", decimal preco = 58, string? descricao = "Molho e queijo",
        string? ingredientes = "Tomate, Queijo", string? capa = "foto.webp")
    {
        return new Pizza(sabor, preco, descricao, Classicas, ingredientes, capa);
    }

    [Theory]
    [InlineData(Tamanho.Pequena, 58)]
    [InlineData(Tamanho.Media, 73)]
    [InlineData(Tamanho.Grande, 83)]
    public void CalcularPreco_soma_o_acrescimo_do_tamanho(Tamanho tamanho, int esperado)
    {
        Assert.Equal(esperado, CriarPizza().CalcularPreco(tamanho));
    }

    [Fact]
    public void CalcularPreco_nao_altera_o_preco_da_pizza()
    {
        var pizza = CriarPizza();

        pizza.CalcularPreco(Tamanho.Grande);

        Assert.Equal(58, pizza.Preco);
    }

    [Fact]
    public void CalcularPreco_recusa_tamanho_invalido()
    {
        Assert.Throws<DominioException>(() => CriarPizza().CalcularPreco(default));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Textos_obrigatorios_nao_podem_ficar_vazios(string? vazio)
    {
        Assert.Throws<DominioException>(() => CriarPizza(sabor: vazio));
        Assert.Throws<DominioException>(() => CriarPizza(descricao: vazio));
        Assert.Throws<DominioException>(() => CriarPizza(ingredientes: vazio));
        Assert.Throws<DominioException>(() => CriarPizza(capa: vazio));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    [InlineData(10000)]
    public void Preco_fora_do_limite_e_recusado(int preco)
    {
        Assert.Throws<DominioException>(() => CriarPizza(preco: preco));
    }

    [Fact]
    public void Categoria_e_obrigatoria()
    {
        Assert.Throws<DominioException>(() => new Pizza("Marguerita", 58, "Molho", null, "Queijo", "foto.webp"));
    }

    [Fact]
    public void Atualizar_com_erro_mantem_os_dados_antigos()
    {
        var pizza = CriarPizza();

        Assert.Throws<DominioException>(() => pizza.Atualizar("Outro sabor", 60, "", Classicas, "Queijo", "foto.webp"));

        Assert.Equal("Marguerita", pizza.Sabor);
        Assert.Equal(58, pizza.Preco);
    }
}
