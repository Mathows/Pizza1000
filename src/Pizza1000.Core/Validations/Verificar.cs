using Pizza1000.Core.Exceptions;

namespace Pizza1000.Core.Validations;

public static class Verificar
{
    public static string TextoObrigatorio(string? valor, string message)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new DominioException(message);

        return valor.Trim();
    
    }

    public static decimal PrecoMaiorQueZero(decimal valor, string message)
    {
        if (valor <= 0)
            throw new DominioException(message);

        return valor;
    }

}
