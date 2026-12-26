using System.Net;
using System.Net.Http.Json;
using Pizza1000.Api.Dtos;

namespace Pizza1000.Api.Tests;

public class ReservasTests : IClassFixture<ApiDeTeste>
{
    private readonly ApiDeTeste _api;

    public ReservasTests(ApiDeTeste api)
    {
        _api = api;
    }

    // Uma terça-feira distante o bastante para nunca estar no passado; cada teste usa uma semana diferente
    private static DateOnly Terca(int semana)
    {
        var data = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(7 * semana);
        while (data.DayOfWeek != DayOfWeek.Tuesday)
            data = data.AddDays(1);
        return data;
    }

    private static object Pedido(DateOnly data, int mesaId = 1, string horario = "19:30", int pessoas = 2)
    {
        return new
        {
            mesaId, data, horario, pessoas,
            clienteNome = "Ana", clienteTelefone = "(11) 90000-0000", clienteEmail = "ana@example.com", observacoes = ""
        };
    }

    private async Task<bool> MesaLivreAsync(HttpClient cliente, DateOnly data, int mesaId)
    {
        var mesas = await cliente.GetFromJsonAsync<List<MesaResponse>>(
            $"/api/mesas/disponiveis?data={data:yyyy-MM-dd}&horario=19:30&pessoas=2");
        Assert.Equal(12, mesas!.Count);
        return mesas.Single(m => m.Id == mesaId).Disponivel;
    }

    [Fact]
    public async Task Reservar_ocupa_a_mesa_e_cancelar_libera()
    {
        var cliente = _api.CriarCliente();
        var data = Terca(1);

        var resposta = await cliente.PostAsJsonAsync("/api/reservas", Pedido(data));
        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        var reserva = (await resposta.Content.ReadFromJsonAsync<ReservaResponse>())!;
        Assert.Matches("^P1000-\\d{4}$", reserva.CodigoReserva);
        Assert.Equal(("01", "19:30", "Confirmada", data), (reserva.MesaNumero, reserva.Horario, reserva.Status, reserva.Data));
        Assert.False(await MesaLivreAsync(cliente, data, 1));
        Assert.Equal(HttpStatusCode.Conflict, (await cliente.PostAsJsonAsync("/api/reservas", Pedido(data))).StatusCode);

        var admin = await _api.CriarAdminAsync();
        var cancelamento = await admin.PatchAsync($"/api/reservas/{reserva.Id}/cancelar", null);
        Assert.Equal("Cancelada", (await cancelamento.Content.ReadFromJsonAsync<ReservaResponse>())!.Status);
        Assert.True(await MesaLivreAsync(cliente, data, 1));
        Assert.Equal(HttpStatusCode.Created, (await cliente.PostAsJsonAsync("/api/reservas", Pedido(data))).StatusCode);

        var lista = await admin.GetFromJsonAsync<List<ReservaResponse>>($"/api/reservas?data={data:yyyy-MM-dd}");
        Assert.Equal(2, lista!.Count);
    }

    [Fact]
    public async Task Pedidos_simultaneos_geram_uma_unica_reserva()
    {
        var cliente = _api.CriarCliente();
        var data = Terca(2);

        var respostas = await Task.WhenAll(Enumerable.Range(0, 8)
            .Select(_ => cliente.PostAsJsonAsync("/api/reservas", Pedido(data, mesaId: 5))));

        Assert.Equal(1, respostas.Count(r => r.StatusCode == HttpStatusCode.Created));
        Assert.Equal(7, respostas.Count(r => r.StatusCode == HttpStatusCode.Conflict));
    }

    [Fact]
    public async Task Regras_da_casa_respondem_400()
    {
        var cliente = _api.CriarCliente();
        var data = Terca(3);

        Assert.Equal(HttpStatusCode.BadRequest, (await cliente.PostAsJsonAsync("/api/reservas", Pedido(data.AddDays(-1)))).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await cliente.PostAsJsonAsync("/api/reservas", Pedido(data, horario: "17:00"))).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await cliente.PostAsJsonAsync("/api/reservas", Pedido(data, pessoas: 3))).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await cliente.PostAsJsonAsync("/api/reservas", Pedido(data, mesaId: 99))).StatusCode);
    }

    [Fact]
    public async Task Dados_de_clientes_exigem_login()
    {
        var cliente = _api.CriarCliente();

        Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync("/api/reservas")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.PatchAsync("/api/reservas/1/cancelar", null)).StatusCode);
    }
}
