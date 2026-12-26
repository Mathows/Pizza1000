namespace Pizza1000.Core.Validations;

public static class ErrorMessage
{
    public const string Nome = "O nome é obrigatório";
    public const string Categoria = "A categoria é obrigatória";
    public const string Descricao = "A descrição é obrigatória";
    public const string Preco = "O preço deve ser maior que R$ 0,00";
    public const string PrecoMaximo = "O preço deve ser de no máximo R$ 9.999,99";
    public const string Sabor = "O sabor é obrigatório";
    public const string Ingredientes = "Os ingredientes são obrigatórios";
    public const string Capa = "A capa é obrigatória";
    public const string TamanhoInvalido = "Tamanho inválido";

    public const string PizzaNaoEncontrada = "Pizza não encontrada";
    public const string CategoriaNaoEncontrada = "Categoria não encontrada";
    public const string MesaNaoEncontrada = "Mesa não encontrada";
    public const string ReservaNaoEncontrada = "Reserva não encontrada";

    public const string Telefone = "O telefone é obrigatório";
    public const string Email = "Informe um e-mail válido";
    public const string Data = "A data é obrigatória";
    public const string Horario = "Horário indisponível. Escolha 18:30, 19:30, 20:30 ou 21:30";
    public const string Segunda = "A casa fecha às segundas-feiras. Escolha de terça a domingo";
    public const string DataPassada = "Esse horário já passou. Escolha outro";
    public const string Pessoas = "Informe pelo menos uma pessoa";
    public const string MesaOcupada = "Essa mesa acabou de ser reservada neste horário. Escolha outra";
}
