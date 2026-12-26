using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Pizza1000.Api.Dtos;

namespace Pizza1000.Api.Tests;

public class PizzasTests : IClassFixture<ApiDeTeste>
{
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 0, 1];
    private readonly ApiDeTeste _api;

    public PizzasTests(ApiDeTeste api)
    {
        _api = api;
    }

    private static MultipartFormDataContent Formulario(byte[]? foto, string preco = "58.5", string sabor = "Diavola")
    {
        var form = new MultipartFormDataContent
        {
            { new StringContent(sabor), "sabor" },
            { new StringContent("Autorais"), "categoria" },
            { new StringContent("Picante"), "descricao" },
            { new StringContent("Salame, Pimenta"), "ingredientes" },
            { new StringContent(preco), "preco" }
        };
        if (foto is not null)
            form.Add(new ByteArrayContent(foto), "foto", "../../foto.exe");
        return form;
    }

    [Fact]
    public async Task Lista_traz_o_cardapio_inicial()
    {
        var pizzas = await _api.CriarCliente().GetFromJsonAsync<List<PizzaResponse>>("/api/pizzas");

        var marguerita = pizzas!.Single(p => p.Id == 1);
        Assert.Equal("Marguerita da Fornalha", marguerita.Sabor);
        Assert.Equal("Clássicas", marguerita.Categoria);
        Assert.Equal("assets/img/pizzas/marguerita-fornalha.webp", marguerita.Capa);
        Assert.True(pizzas!.Count >= 7);
    }

    [Fact]
    public async Task Busca_ignora_acentos_e_maiusculas()
    {
        var pizzas = await _api.CriarCliente().GetFromJsonAsync<List<PizzaResponse>>("/api/pizzas?pesquisar=PARMESAO");

        Assert.Equal("Quatro Queijos Artesanais", Assert.Single(pizzas!).Sabor);
    }

    [Fact]
    public async Task Id_inexistente_responde_404_com_mensagem()
    {
        var resposta = await _api.CriarCliente().GetAsync("/api/pizzas/999");

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
        var json = await resposta.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Pizza não encontrada", json.GetProperty("message").GetString());
    }

    [Fact]
    public async Task Sem_login_nao_altera_o_cardapio()
    {
        var cliente = _api.CriarCliente();

        Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.PostAsync("/api/pizzas", Formulario(Png))).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.PutAsJsonAsync("/api/pizzas/1", new { })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.DeleteAsync("/api/pizzas/1")).StatusCode);
    }

    [Fact]
    public async Task Cadastro_edicao_e_exclusao_com_foto()
    {
        var admin = await _api.CriarAdminAsync();

        var criacao = await admin.PostAsync("/api/pizzas", Formulario(Png));
        Assert.Equal(HttpStatusCode.Created, criacao.StatusCode);
        var criada = (await criacao.Content.ReadFromJsonAsync<PizzaResponse>())!;
        Assert.Equal(58.5m, criada.Preco);
        Assert.Matches("^[0-9a-f]{32}\\.png$", criada.Capa);
        Assert.Equal(Png, await admin.GetByteArrayAsync($"/imagem/{criada.Capa}"));

        // Sem foto nova: JSON, mantendo a capa atual
        var edicao = await admin.PutAsJsonAsync($"/api/pizzas/{criada.Id}",
            new { sabor = "Diavola forte", categoria = "Clássicas", descricao = "Mais picante", ingredientes = "Salame", preco = 61 });
        var editada = (await edicao.Content.ReadFromJsonAsync<PizzaResponse>())!;
        Assert.Equal(("Diavola forte", "Clássicas", 61m, criada.Capa), (editada.Sabor, editada.Categoria, editada.Preco, editada.Capa));

        // Com foto nova: a antiga é apagada
        var troca = await admin.PutAsync($"/api/pizzas/{criada.Id}", Formulario(Png));
        var trocada = (await troca.Content.ReadFromJsonAsync<PizzaResponse>())!;
        Assert.NotEqual(criada.Capa, trocada.Capa);
        Assert.Equal(HttpStatusCode.NotFound, (await admin.GetAsync($"/imagem/{criada.Capa}")).StatusCode);

        Assert.Equal(HttpStatusCode.NoContent, (await admin.DeleteAsync($"/api/pizzas/{criada.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await admin.GetAsync($"/api/pizzas/{criada.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await admin.GetAsync($"/imagem/{trocada.Capa}")).StatusCode);
    }

    [Fact]
    public async Task Dados_invalidos_respondem_400()
    {
        var admin = await _api.CriarAdminAsync();
        var texto = "isto nao e uma imagem"u8.ToArray();

        Assert.Equal(HttpStatusCode.BadRequest, (await admin.PostAsync("/api/pizzas", Formulario(null))).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await admin.PostAsync("/api/pizzas", Formulario(texto))).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await admin.PostAsync("/api/pizzas", Formulario(Png, preco: "0"))).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await admin.PostAsync("/api/pizzas", Formulario(Png, preco: "abc"))).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await admin.PostAsync("/api/pizzas", Formulario(Png, sabor: " "))).StatusCode);
    }
}
