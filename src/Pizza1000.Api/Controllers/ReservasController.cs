using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Pizza1000.Api.Dtos;
using Pizza1000.Core.Exceptions;
using Pizza1000.Core.Interfaces;
using Pizza1000.Core.Services;
using Pizza1000.Core.Validations;

namespace Pizza1000.Api.Controllers;

[ApiController]
[Route("api/reservas")]
public class ReservasController : ControllerBase
{
    private readonly ReservaService _service;
    private readonly IReservaRepository _reservas;

    public ReservasController(ReservaService service, IReservaRepository reservas)
    {
        _service = service;
        _reservas = reservas;
    }

    [HttpPost]
    [EnableRateLimiting("reservas")]
    public async Task<ActionResult<ReservaResponse>> Criar(ReservaRequest dados)
    {
        if (dados.Data is null)
            throw new DominioException(ErrorMessage.Data);

        if (!TimeOnly.TryParseExact(dados.Horario, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var horario))
            throw new DominioException(ErrorMessage.Horario);

        var reserva = await _service.CriarAsync(new NovaReserva(dados.MesaId, dados.Data.Value, horario, dados.Pessoas,
            dados.ClienteNome, dados.ClienteTelefone, dados.ClienteEmail, dados.Observacoes));

        return StatusCode(StatusCodes.Status201Created, ReservaResponse.De(reserva));
    }

    // As duas ações abaixo mostram dados de clientes, por isso exigem login
    [HttpGet]
    [Authorize]
    public async Task<ActionResult<List<ReservaResponse>>> Listar(DateOnly? data)
    {
        var reservas = await _reservas.ListarAsync(data);
        return Ok(reservas.Select(ReservaResponse.De).ToList());
    }

    [HttpPatch("{id:int}/cancelar")]
    [Authorize]
    public async Task<ActionResult<ReservaResponse>> Cancelar(int id)
    {
        return Ok(ReservaResponse.De(await _service.CancelarAsync(id)));
    }
}
