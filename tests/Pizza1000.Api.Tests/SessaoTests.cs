using System.Net;
using System.Net.Http.Json;

namespace Pizza1000.Api.Tests;

public class SessaoTests : IClassFixture<ApiDeTeste>
{
    private readonly ApiDeTeste _api;

    public SessaoTests(ApiDeTeste api)
    {
        _api = api;
    }

    [Fact]
    public async Task Entrar_e_sair()
    {
        var admin = await _api.CriarAdminAsync();
        Assert.Equal(HttpStatusCode.OK, (await admin.GetAsync("/api/sessao")).StatusCode);

        await admin.DeleteAsync("/api/sessao");
        Assert.Equal(HttpStatusCode.Unauthorized, (await admin.GetAsync("/api/sessao")).StatusCode);
    }

    [Fact]
    public async Task Senha_errada_e_recusada_e_muitas_tentativas_sao_bloqueadas()
    {
        // API própria, para o bloqueio não atrapalhar os outros testes
        using var api = new ApiDeTeste();
        var cliente = api.CriarCliente();
        var respostas = new List<HttpStatusCode>();

        for (var i = 0; i < 12; i++)
            respostas.Add((await cliente.PostAsJsonAsync("/api/sessao", new { usuario = "admin", senha = "errada" })).StatusCode);

        Assert.Equal(HttpStatusCode.Unauthorized, respostas[0]);
        Assert.Equal(HttpStatusCode.TooManyRequests, respostas[^1]);
    }
}
