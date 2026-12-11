using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Domain.Exceptions;

namespace OtimizaSeller.API.Middlewares
{
    public class OtimizaSellerMIddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<OtimizaSellerMIddleware> _logger;

        public OtimizaSellerMIddleware(RequestDelegate next, ILogger<OtimizaSellerMIddleware> logger) 
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context) 
        {
            try
            {
                await _next(context);
            }
            catch (RequisicaoInvalidaException ex) 
            {
                _logger.LogWarning(ex, "Requisição inválida: {Message}", ex.Message);

                context.Response.StatusCode = 400;
                await context.Response.WriteAsJsonAsync(OtimizaSellerRes<object>.Falha(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception não tratada: {Message}", ex.Message);
                context.Response.StatusCode= 500;
                await context.Response.WriteAsJsonAsync(OtimizaSellerRes<object>.Falha(ex.Message));
            }
        }
    }
}
