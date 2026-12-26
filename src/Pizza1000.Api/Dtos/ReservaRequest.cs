namespace Pizza1000.Api.Dtos;

public record ReservaRequest(
    int MesaId,
    DateOnly? Data,
    string? Horario,
    int Pessoas,
    string? ClienteNome,
    string? ClienteTelefone,
    string? ClienteEmail,
    string? Observacoes);
