
using Microsoft.EntityFrameworkCore;
using StockFlow.Api.Models; //Importamos producto para usarlo en el DbSet

namespace StockFlow.Api.Data; //Namespace va despues de los using


public class AppDbContext : DbContext //DbContext es la clase base para trabajar con Entity Framework Core
{
        //Aquí se definirán las entidades y la configuración de la base de datos
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) //Constructor que recibe las opciones de configuración para la base de datos
    {
    }

    public DbSet<Product> Products { get; set; } //DbSet representa una colección de entidades del tipo Product en la base de datos
    public DbSet<Category> Categories { get; set; } //DbSet representa una colección de entidades del tipo Category en la base de datos
}
