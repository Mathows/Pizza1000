using Pizza1000.Core.Exceptions;

namespace Pizza1000.Core.Validations;

public static class Verificar
{
    private const decimal PrecoMaximo = 9999.99m;

    public static string TextoObrigatorio(string? valor, string message, int maximo = 200)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new DominioException(message);

        return LimitarTexto(valor, maximo);
    }

    public static string TextoOpcional(string? valor, int maximo = 200)
    {
        return LimitarTexto(valor ?? string.Empty, maximo);
    }

    public static decimal PrecoMaiorQueZero(decimal valor, string message)
    {
        if (valor <= 0)
            throw new DominioException(message);

        if (valor > PrecoMaximo)
            throw new DominioException(ErrorMessage.PrecoMaximo);

        return valor;
    }

    // O banco também limita o tamanho das colunas; aqui o erro chega ao usuário com uma mensagem clara
    private static string LimitarTexto(string valor, int maximo)
    {
        var texto = valor.Trim();

        if (texto.Length > maximo)
            throw new DominioException($"Um dos textos passou do limite de {maximo} caracteres");

        return texto;
    }
}
