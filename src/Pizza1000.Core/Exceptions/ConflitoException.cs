namespace Pizza1000.Core.Exceptions;

// Regra quebrada porque outra pessoa chegou antes (a API responde 409)
public class ConflitoException : DominioException
{
    public ConflitoException(string message) : base(message)
    {
    }
}
