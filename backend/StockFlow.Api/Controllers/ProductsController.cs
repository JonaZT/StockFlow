using Microsoft.AspNetCore.Mvc;
using StockFlow.Api.Models;
using StockFlow.Api.Data;

namespace StockFlow.Api.Controllers; //Los controllers manejan peticiones


[ApiController] //Para indicar que esta clase es un controlador de API
[Route("[controller]")] //Para ruta base
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context; //Inyección de dependencias para acceder a la base de datos

    public ProductsController(AppDbContext context) //Constructor que recibe la conexion de la base de datos
    {
        _context = context; //Asignamos el contexto a una variable local para usarlo en los métodos del controlador
    }
    private static readonly string[] productos =
    [
        "Carnes", "Bebidas", "Limpieza", "Verduras", "Frutas", "Lácteos", "Panadería", "Congelados", "Otros"
    ]; //Lista  de categorías de productos

    [HttpGet(Name = "GetAll")]
    public IEnumerable<Product> Get()
    {
        return _context.Products.ToList();
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Product product) //Metodo que recibe un producto desde el cuerpo de la petición (postman) y lo guarda en la base de datos
    {
        _context.Products.Add(product); 
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = product.Id }, product); 
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id) //Metodo que recibe un id por la ruta y devuelve el producto correspondiente
    {
        var product = await _context.Products.FindAsync(id); //Busca el producto en la base de datos por su id
        if (product == null) //Si no encuentra el producto, devuelve un error 404
        {
            return NotFound();
        }
        return Ok(product); //Si encuentra el producto, devuelve un 200 con el producto en el cuerpo de la respuesta
        
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Product product)
    {   
        var existing = await _context.Products.FindAsync(id);
        if (existing == null) return NotFound(); //Si no encuentra el producto, devuelve un error 404
        // aquí actualizas los campos de existing con los valores de product
        existing.Name = product.Name;
        existing.Price = product.Price;
        existing.Stock = product.Stock;
        await _context.SaveChangesAsync();

        return NoContent(); //Devuelve un 204 indicando que la actualización fue exitosa pero no hay contenido para devolver
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {   
        var product=await _context.Products.FindAsync(id);
        if (product == null) return NotFound(); //Si no encuentra el producto, devuelve un error 404
        _context.Products.Remove(product); //Elimina el producto de la base de datos
        await _context.SaveChangesAsync(); //Guarda los cambios en la base de datos

        return NoContent(); //Devuelve un 204 indicando que la eliminación fue exitosa pero no hay contenido para devolver
    }
}
