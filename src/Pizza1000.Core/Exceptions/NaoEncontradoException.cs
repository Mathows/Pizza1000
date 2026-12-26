namespace Pizza1000.Core.Exceptions;

// O registro pedido não existe (a API responde 404)
public class NaoEncontradoException : DominioException
{
    public NaoEncontradoException(string message) : base(message)
    {
    }
}
