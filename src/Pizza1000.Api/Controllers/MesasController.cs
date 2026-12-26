using Microsoft.AspNetCore.Mvc;
using Pizza1000.Api.Dtos;
using Pizza1000.Core.Interfaces;

namespace Pizza1000.Api.Controllers;

[ApiController]
[Route("api/mesas")]
public class MesasController : ControllerBase
{
    private readonly IMesaRepository _mesas;
    private readonly IReservaRepository _reservas;

    public MesasController(IMesaRepository mesas, IReservaRepository reservas)
    {
        _mesas = mesas;
        _reservas = reservas;
    }

    // Devolve todas as mesas, inclusive as ocupadas, porque o site desenha o mapa completo do salão
    [HttpGet("disponiveis")]
    public async Task<ActionResult<List<MesaResponse>>> Disponiveis(DateOnly data, TimeOnly horario)
    {
        var mesas = await _mesas.ListarAsync();
        var ocupadas = await _reservas.MesasOcupadasAsync(data, horario);

        return Ok(mesas.Select(m => new MesaResponse(
            Id: m.Id,
            Numero: m.Numero,
            Ambiente: m.Ambiente,
            Capacidade: m.Capacidade,
            Observacao: m.Observacao,
            Disponivel: !ocupadas.Contains(m.Id))).ToList());
    }
}
