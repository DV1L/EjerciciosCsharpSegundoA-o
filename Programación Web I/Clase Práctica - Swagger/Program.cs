namespace Clase_Práctica___Swagger
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Agregar servicios para usar controladores (Web API)
            builder.Services.AddControllers();

            // Agregar Swagger para documentación de la API
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configurar la tubería de solicitud HTTP
            if (app.Environment.IsDevelopment())
            {
                // Habilitar Swagger en desarrollo
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();

            // Mapea los controladores
            app.MapControllers();

            // Iniciar la aplicación
            app.Run();
        }
    }
}
