using System.Security.Cryptography;
using Pizza1000.Core.Entities;
using Pizza1000.Core.Exceptions;
using Pizza1000.Core.Interfaces;
using Pizza1000.Core.Validations;

namespace Pizza1000.Core.Services;

public record NovaReserva(int MesaId, DateOnly Data, TimeOnly Horario, int Pessoas,
    string? ClienteNome, string? ClienteTelefone, string? ClienteEmail, string? Observacoes);

// Regras que envolvem mais de uma entidade: a mesa, a reserva nova e as que já existem
public class ReservaService
{
    private static readonly TimeZoneInfo FusoDaCasa = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");

    private readonly IMesaRepository _mesas;
    private readonly IReservaRepository _reservas;
    private readonly TimeProvider _relogio;

    public ReservaService(IMesaRepository mesas, IReservaRepository reservas, TimeProvider relogio)
    {
        _mesas = mesas;
        _reservas = reservas;
        _relogio = relogio;
    }

    public async Task<Reserva> CriarAsync(NovaReserva nova)
    {
        var mesa = await _mesas.BuscarPorIdAsync(nova.MesaId)
            ?? throw new NaoEncontradoException(ErrorMessage.MesaNaoEncontrada);

        // O servidor pode estar em outro fuso; a regra vale para o horário da pizzaria
        var agora = TimeZoneInfo.ConvertTime(_relogio.GetUtcNow(), FusoDaCasa).DateTime;

        var reserva = new Reserva(await GerarCodigoAsync(), mesa, nova.Data, nova.Horario, nova.Pessoas,
            nova.ClienteNome, nova.ClienteTelefone, nova.ClienteEmail, nova.Observacoes, agora);

        var ocupadas = await _reservas.MesasOcupadasAsync(nova.Data, nova.Horario);
        if (ocupadas.Contains(mesa.Id))
            throw new ConflitoException(ErrorMessage.MesaOcupada);

        await _reservas.AdicionarAsync(reserva);
        return reserva;
    }

    public async Task<Reserva> CancelarAsync(int id)
    {
        var reserva = await _reservas.BuscarPorIdAsync(id)
            ?? throw new NaoEncontradoException(ErrorMessage.ReservaNaoEncontrada);

        reserva.Cancelar();
        await _reservas.SalvarAsync();
        return reserva;
    }

    private async Task<string> GerarCodigoAsync()
    {
        for (var tentativa = 0; tentativa < 50; tentativa++)
        {
            var codigo = $"P1000-{RandomNumberGenerator.GetInt32(1000, 10000)}";
            if (!await _reservas.CodigoExisteAsync(codigo))
                return codigo;
        }

        throw new InvalidOperationException("Não foi possível gerar um código de reserva livre.");
    }
}
