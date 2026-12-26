using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

namespace Pizza1000.Api.Tests;

// Sobe a API inteira na memória, com um banco SQLite e uma pasta de fotos descartáveis
public class ApiDeTeste : WebApplicationFactory<Program>
{
    private readonly string _pasta = Directory.CreateTempSubdirectory("pizza1000-testes-").FullName;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testes");
        builder.UseSetting("Banco", "Sqlite");
        builder.UseSetting("ConnectionStrings:DefaultConnection", $"Data Source={Path.Combine(_pasta, "teste.db")}");
        builder.UseSetting("PastaDeFotos", Path.Combine(_pasta, "fotos"));
        builder.UseSetting("Admin:Usuario", "admin");
        builder.UseSetting("Admin:Senha", "senha-de-teste");
    }

    // O cookie de login só trafega em HTTPS
    public HttpClient CriarCliente()
    {
        return CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });
    }

    public async Task<HttpClient> CriarAdminAsync()
    {
        var cliente = CriarCliente();
        var resposta = await cliente.PostAsJsonAsync("/api/sessao", new { usuario = "admin", senha = "senha-de-teste" });
        resposta.EnsureSuccessStatusCode();
        return cliente;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        SqliteConnection.ClearAllPools();
        if (Directory.Exists(_pasta))
            Directory.Delete(_pasta, recursive: true);
    }
}
