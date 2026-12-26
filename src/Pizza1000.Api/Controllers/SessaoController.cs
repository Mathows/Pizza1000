using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Pizza1000.Api.Dtos;

namespace Pizza1000.Api.Controllers;

// Login do painel. Há um único administrador, definido na configuração (Admin:Usuario e Admin:Senha)
[ApiController]
[Route("api/sessao")]
public class SessaoController : ControllerBase
{
    private readonly IConfiguration _configuracao;

    public SessaoController(IConfiguration configuracao)
    {
        _configuracao = configuracao;
    }

    [HttpGet]
    [Authorize]
    public IActionResult Atual()
    {
        return Ok(new { usuario = User.Identity!.Name });
    }

    [HttpPost]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> Entrar(LoginRequest dados)
    {
        var usuario = _configuracao["Admin:Usuario"]!;
        var usuarioCerto = Iguais(dados.Usuario, usuario);
        var senhaCerta = Iguais(dados.Senha, _configuracao["Admin:Senha"]!);

        // A mensagem não diz qual dos dois está errado, para não ajudar quem tenta adivinhar
        if (!usuarioCerto || !senhaCerta)
            return Unauthorized(new { message = "Usuário ou senha incorretos" });

        var identidade = new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, usuario)], CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identidade));
        return Ok(new { usuario });
    }

    [HttpDelete]
    public async Task<IActionResult> Sair()
    {
        await HttpContext.SignOutAsync();
        return NoContent();
    }

    // Comparação em tempo constante: o tempo de resposta não revela quantas letras estão certas
    private static bool Iguais(string? recebido, string esperado)
    {
        return CryptographicOperations.FixedTimeEquals(
            SHA256.HashData(Encoding.UTF8.GetBytes(recebido ?? string.Empty)),
            SHA256.HashData(Encoding.UTF8.GetBytes(esperado)));
    }
}
