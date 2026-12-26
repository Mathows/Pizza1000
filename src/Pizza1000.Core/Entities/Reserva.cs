using System.Net.Mail;
using Pizza1000.Core.Enums;
using Pizza1000.Core.Exceptions;
using Pizza1000.Core.Validations;

namespace Pizza1000.Core.Entities;

public class Reserva
{
    public const int NomeMaximo = 120;
    public const int TelefoneMaximo = 30;
    public const int EmailMaximo = 160;
    public const int ObservacoesMaximo = 500;

    public static readonly IReadOnlyList<TimeOnly> Horarios =
    [
        new(18, 30), new(19, 30), new(20, 30), new(21, 30)
    ];

    public int Id { get; private set; }
    public string CodigoReserva { get; private set; }
    public Mesa Mesa { get; private set; }
    public int MesaId { get; private set; }
    public DateOnly Data { get; private set; }
    public TimeOnly Horario { get; private set; }
    public int Pessoas { get; private set; }
    public string ClienteNome { get; private set; }
    public string ClienteTelefone { get; private set; }
    public string ClienteEmail { get; private set; }
    public string Observacoes { get; private set; }
    public StatusReserva Status { get; private set; }
    public DateTime CriadaEm { get; private set; }

    // "agora" vem de fora para que os testes possam escolher o dia e a hora
    public Reserva(string codigo, Mesa mesa, DateOnly data, TimeOnly horario, int pessoas,
        string? clienteNome, string? clienteTelefone, string? clienteEmail, string? observacoes, DateTime agora)
    {
        VerificarDataHorario(data, horario, agora);
        mesa.VerificarCapacidade(pessoas);

        CodigoReserva = codigo;
        Mesa = mesa;
        MesaId = mesa.Id;
        Data = data;
        Horario = horario;
        Pessoas = pessoas;
        ClienteNome = Verificar.TextoObrigatorio(clienteNome, ErrorMessage.Nome, NomeMaximo);
        ClienteTelefone = Verificar.TextoObrigatorio(clienteTelefone, ErrorMessage.Telefone, TelefoneMaximo);
        ClienteEmail = VerificarEmail(clienteEmail);
        Observacoes = Verificar.TextoOpcional(observacoes, ObservacoesMaximo);
        Status = StatusReserva.Confirmada;
        CriadaEm = agora;
    }

    // Usado só pelo EF Core
    private Reserva()
    {
        CodigoReserva = ClienteNome = ClienteTelefone = ClienteEmail = Observacoes = string.Empty;
        Mesa = null!;
    }

    public void Cancelar()
    {
        Status = StatusReserva.Cancelada;
    }

    private static void VerificarDataHorario(DateOnly data, TimeOnly horario, DateTime agora)
    {
        if (data.DayOfWeek == DayOfWeek.Monday)
            throw new DominioException(ErrorMessage.Segunda);

        if (!Horarios.Contains(horario))
            throw new DominioException(ErrorMessage.Horario);

        if (data.ToDateTime(horario) <= agora)
            throw new DominioException(ErrorMessage.DataPassada);
    }

    private static string VerificarEmail(string? email)
    {
        var texto = Verificar.TextoObrigatorio(email, ErrorMessage.Email, EmailMaximo);

        if (!MailAddress.TryCreate(texto, out var endereco) || endereco.Address != texto)
            throw new DominioException(ErrorMessage.Email);

        return texto;
    }
}
