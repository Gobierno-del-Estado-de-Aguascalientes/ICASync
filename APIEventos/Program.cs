
using APIEventos.Dto;
using APIEventos.Services;
using ApiICA.Middlewares;
using AngleSharp.Html.Parser;

namespace APIEventos
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthentication();
            builder.Services.AddAuthorization();
            builder.Services.AddControllers();
            builder.Services.AddScoped<DatabaseService>();
            builder.Services.AddScoped<ICAService>();
            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
            builder.Services.AddProblemDetails();
            builder.Services.AddSingleton<IHtmlParser,HtmlParser>();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {

            }

            app.UseMiddleware<BasicAuthMiddleware>();
            app.UseHttpsRedirection();
            app.UseExceptionHandler();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}
