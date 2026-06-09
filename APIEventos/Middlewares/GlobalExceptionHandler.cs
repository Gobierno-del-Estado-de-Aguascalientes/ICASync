using APIEventos.Dto;
using Microsoft.AspNetCore.Diagnostics;

namespace ApiICA.Middlewares
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext context,
            Exception ex,
            CancellationToken cancellationToken)
        {
            //context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(ResponseDto<object>.Failure($"Se genero un error al momento de procesar la solicitud. Excepción {ex.Message}"), cancellationToken);
            return true;
        }
    }
}
