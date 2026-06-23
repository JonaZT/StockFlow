
using Microsoft.EntityFrameworkCore;
using StockFlow.Api.Models; //Importamos producto para usarlo en el DbSet

namespace StockFlow.Api.Data; //Namespace va despues de los using

//La clase AppDbContext hereda de DbContext, que es la clase base para trabajar con Entity Framework Core. Esta clase representa la sesión con la base de datos y nos permite consultar y guardar instancias de nuestras entidades.
//Movement necesita estar registrado en AppDbContext como DbSet, igual que hiciste con Category. Sin eso, EF Core no sabe que esta clase debe convertirse en tabla.
public class AppDbContext : DbContext //DbContext es la clase base para trabajar con Entity Framework Core
{
        //Aquí se definirán las entidades y la configuración de la base de datos
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) //Constructor que recibe las opciones de configuración para la base de datos
    {
    }

    public DbSet<Product> Products { get; set; } //DbSet representa una colección de entidades del tipo Product en la base de datos
    public DbSet<Category> Categories { get; set; } //DbSet representa una colección de entidades del tipo Category en la base de datos
    public DbSet<Movement> Movements { get; set; } //Para que EF Core sepa que la clase Movement debe convertirse en tabla, se agrega un DbSet para ella. Esto permite realizar operaciones CRUD sobre los movimientos de stock en la base de datos.
}
