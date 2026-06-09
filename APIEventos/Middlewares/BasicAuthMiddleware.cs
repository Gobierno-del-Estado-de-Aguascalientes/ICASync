using APIEventos.Dto;
using System.Net.Http.Headers;
using System.Text;

namespace ApiICA.Middlewares
{
    public class BasicAuthMiddleware
    {
        private readonly string _user;
        private readonly string _password;
        private readonly RequestDelegate _next;
        public BasicAuthMiddleware(IConfiguration configuration, RequestDelegate next)
        {
            _user = configuration.GetValue<string>("BasicAuth:User");
            _password = configuration.GetValue<string>("BasicAuth:Password");
            if (string.IsNullOrEmpty(_user) || string.IsNullOrEmpty(_password))
            {
                throw new NullReferenceException("¡No se han encontrado las configuraciones de la Autenticación!");
            }
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            if (!context.Request.Headers.ContainsKey("Authorization"))
            {
                context.Response.Headers["WWW-Authenticate"] = "Basic realm=\"SyncEvents\"";
                await context.Response.WriteAsJsonAsync(ResponseDto<object>.Failure("Las credenciales de acceso no hasn sido enviadas"));
                return;
            }

            try
            {
                var authHeader = AuthenticationHeaderValue.Parse(context.Request.Headers["Authorization"]);
                var credentialBytes = Convert.FromBase64String(authHeader.Parameter);
                var credentials = Encoding.UTF8.GetString(credentialBytes).Split(':', 2);
                var user = credentials[0];
                var pass = credentials[1];

                if (user == _user && pass == _password)
                {
                    await _next(context);
                }
                else
                {
                    await context.Response.WriteAsJsonAsync(ResponseDto<object>.Failure("Las credenciales de acceso son incorrectas"));

                }
            }
            catch (Exception ex)
            {
                await context.Response.WriteAsJsonAsync(ResponseDto<object>.Failure($"Fallo al momento de validar las credenciales {ex.Message}"));
            }
        }
    }
}
