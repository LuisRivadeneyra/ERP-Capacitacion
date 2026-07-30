using Summit.Capacitacion.Data.Cap;
using Summit.Capacitacion.Data.Helpers;
using Summit.Capacitacion.Logic.Cap;

namespace Summit.Capacitacion
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Para obtener connection string del appsettings 
            
            var connectionString = builder.Configuration.GetConnectionString("PostgresConnection");

            // ?? para configurar helpdata
            HelpData.Configure(connectionString);

            
            // controllers
            
            builder.Services.AddControllers();

            
            // Swagger 
            
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            
            // Dependencias para inyeccion de 3 capas
            
            builder.Services.AddScoped<CapUsuarioLogic>();
            builder.Services.AddScoped<CapUsuarioData>();

            
            // Cors
            
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll",
                    policy => policy
                        .AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
            });

            var app = builder.Build();

            
            // swager pipeline 
            
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            
            // Cors enable 
            
            app.UseCors("AllowAll");

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}