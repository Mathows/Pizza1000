using Microsoft.AspNetCore.Diagnostics;
using Pizza1000.Core.Exceptions;

namespace Pizza1000.Api.Erros;

// Um lugar só para transformar exceções em respostas; os controllers não precisam de try/catch
public class TratadorDeErros : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        var (status, message) = exception switch
        {
            NaoEncontradoException => (StatusCodes.Status404NotFound, exception.Message),
            ConflitoException => (StatusCodes.Status409Conflict, exception.Message),
            DominioException => (StatusCodes.Status400BadRequest, exception.Message),
            BadHttpRequestException erro => (erro.StatusCode, "Pedido inválido"),
            _ => (StatusCodes.Status500InternalServerError, "Algo deu errado. Tente novamente em instantes")
        };

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(new { message }, cancellationToken);
        return true;
    }
}
