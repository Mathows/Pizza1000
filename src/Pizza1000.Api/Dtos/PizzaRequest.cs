namespace Pizza1000.Api.Dtos;

// Tudo é opcional aqui de propósito: quem valida e escolhe a mensagem de erro é o Core
public record PizzaRequest(
    string? Sabor,
    string? Categoria,
    string? Descricao,
    string? Ingredientes,
    decimal? Preco);
