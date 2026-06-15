using Microsoft.AspNetCore.Mvc;
using StockFlow.Api.Models;

namespace StockFlow.Api.Controllers; //Los controllers manejan peticiones


[ApiController] //Para indicar que esta clase es un controlador de API
[Route("[controller]")] //Para ruta base
public class ProductsController : ControllerBase
{
    private static readonly string[] productos =
    [
        "Carnes", "Bebidas", "Limpieza", "Verduras", "Frutas", "Lácteos", "Panadería", "Congelados", "Otros"
    ]; //Lista  de categorías de productos

    [HttpGet(Name = "GetProductsController")]  //
    public IEnumerable<Product> Get()
    {
        return Enumerable.Range(1, 5).Select(index => new Product
        {
            Id = index, //Asignamos un Id secuencial a cada producto
            Name = productos[Random.Shared.Next(productos.Length)], //Selecciona un nombre aleatorio de la lista de productos, ejemplo Productos[0] = "Carnes"
            Price = Random.Shared.Next(1, 500),
            Stock = Random.Shared.Next(0, 100)
        })
        .ToArray();
    } //Es una lista de Product por eso le pasamos el modelo Product (Es el contenedor de las variables)
}
