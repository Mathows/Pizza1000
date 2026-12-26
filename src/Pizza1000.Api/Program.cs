using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Pizza1000.Api.Data;
using Pizza1000.Api.Erros;
using Pizza1000.Api.Fotos;
using Pizza1000.Core.Interfaces;
using Pizza1000.Core.Services;

// O site envia preços como "58.5". Sem isto, um servidor em pt-BR leria 585
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);
var configuracao = builder.Configuration;

if (string.IsNullOrWhiteSpace(configuracao["Admin:Usuario"]) || string.IsNullOrWhiteSpace(configuracao["Admin:Senha"]))
    throw new InvalidOperationException("Defina Admin:Usuario e Admin:Senha (variáveis Admin__Usuario e Admin__Senha).");

// Banco: SQL Server no desenvolvimento, SQLite na demonstração publicada
var usarSqlite = configuracao["Banco"] == "Sqlite";
var conexao = configuracao.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (usarSqlite)
        options.UseSqlite(conexao);
    else
        options.UseSqlServer(conexao);
});

// Quem pedir a interface recebe a implementação com EF Core
builder.Services.AddScoped<IPizzaRepository, PizzaRepository>();
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<IMesaRepository, MesaRepository>();
builder.Services.AddScoped<IReservaRepository, ReservaRepository>();
builder.Services.AddScoped<ReservaService>();
builder.Services.AddSingleton(TimeProvider.System);

var pastaDeFotos = Path.GetFullPath(configuracao["PastaDeFotos"] ?? "fotos-enviadas", builder.Environment.ContentRootPath);
Directory.CreateDirectory(pastaDeFotos);
builder.Services.AddSingleton(new ArmazenamentoDeFotos(pastaDeFotos));

builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    options.InvalidModelStateResponseFactory = _ =>
        new BadRequestObjectResult(new { message = "Dados inválidos. Confira os campos" });
});
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<TratadorDeErros>();

builder.Services.AddAuthorization();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.Cookie.Name = "pizza1000";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);

    // Em uma API, quem não está logado recebe 401, não um redirecionamento para uma página
    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return context.Response.WriteAsJsonAsync(new { message = "Entre no painel para continuar" });
    };
});

// Só o site da Pizza1000 pode chamar a API pelo navegador
var origens = configuracao.GetSection("OrigensPermitidas").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(origens).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, cancellationToken) =>
        await context.HttpContext.Response.WriteAsJsonAsync(
            new { message = "Muitas tentativas. Aguarde um minuto" }, cancellationToken);

    options.AddPolicy("login", context => LimitePorMinuto(context, 10));
    options.AddPolicy("reservas", context => LimitePorMinuto(context, 20));
});

var app = builder.Build();

using (var escopo = app.Services.CreateScope())
{
    var banco = escopo.ServiceProvider.GetRequiredService<AppDbContext>().Database;

    // As migrations são do SQL Server; no SQLite, o banco é criado direto do modelo
    if (usarSqlite)
        await banco.EnsureCreatedAsync();
    else
        await banco.MigrateAsync();
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(pastaDeFotos),
    RequestPath = "/imagem",
    OnPrepareResponse = context => context.Context.Response.Headers.XContentTypeOptions = "nosniff"
});
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapGet("/api/status", () => new { status = "ok" });
app.MapControllers();

app.Run();

static RateLimitPartition<string> LimitePorMinuto(HttpContext context, int pedidos)
{
    var ip = context.Connection.RemoteIpAddress?.ToString() ?? "desconhecido";
    return RateLimitPartition.GetFixedWindowLimiter(ip, _ => new FixedWindowRateLimiterOptions
    {
        PermitLimit = pedidos,
        Window = TimeSpan.FromMinutes(1)
    });
}
