namespace Pizza1000.Api.Dtos;

public record MesaResponse(
    int Id,
    string Numero,
    string Ambiente,
    int Capacidade,
    string Observacao,
    bool Disponivel);
