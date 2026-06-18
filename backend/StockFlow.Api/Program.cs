using StockFlow.Api.Data;
using Microsoft.EntityFrameworkCore; //Para usar Entity Framework Core y configurar la conexión a la base de datos

var builder = WebApplication.CreateBuilder(args);

//Añadimos servicios al contenedor de dependencias. Esto es donde se configuran los servicios que la aplicación va a usar, como controladores, bases de datos, etc.
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options => //Sin options no podríamos configurar la conexión a la base de datos
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"), //DefaultConnection es el nombre de la cadena de conexión que se encuentra en appsettings.json
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection")) //AutoDetect detecta automáticamente la versión del servidor MySQL para configurar correctamente Entity Framework Core
    ));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
