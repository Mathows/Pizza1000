using System.Globalization;
using Pizza1000.Core.Entities;

namespace Pizza1000.Api.Dtos;

public record ReservaResponse(
    int Id,
    string CodigoReserva,
    int MesaId,
    string MesaNumero,
    string Ambiente,
    DateOnly Data,
    string Horario,
    int Pessoas,
    string ClienteNome,
    string ClienteTelefone,
    string ClienteEmail,
    string Observacoes,
    string Status,
    DateTime CriadaEm)
{
    public static ReservaResponse De(Reserva reserva)
    {
        return new ReservaResponse(
            Id: reserva.Id,
            CodigoReserva: reserva.CodigoReserva,
            MesaId: reserva.MesaId,
            MesaNumero: reserva.Mesa.Numero,
            Ambiente: reserva.Mesa.Ambiente,
            Data: reserva.Data,
            Horario: reserva.Horario.ToString("HH:mm", CultureInfo.InvariantCulture),
            Pessoas: reserva.Pessoas,
            ClienteNome: reserva.ClienteNome,
            ClienteTelefone: reserva.ClienteTelefone,
            ClienteEmail: reserva.ClienteEmail,
            Observacoes: reserva.Observacoes,
            Status: reserva.Status.ToString(),
            CriadaEm: reserva.CriadaEm);
    }
}
