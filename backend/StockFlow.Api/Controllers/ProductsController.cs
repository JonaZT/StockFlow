using Microsoft.AspNetCore.Mvc;
using StockFlow.Api.Models;
using StockFlow.Api.Data;
using StockFlow.Api.DTOs; //Importamos el espacio de nombres donde se encuentran los DTOs (Data Transfer Objects) para no exponer la entidad completa en las respuestas de la API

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

    [HttpGet(Name = "GetAll")]
    public IEnumerable<ProductResponseDto> Get() 
    {
        var products = _context.Products.ToList(); //Obtenemos la lista de productos de la base de datos
        // Convertimos la lista de productos a una lista de ProductResponseDto para no exponer

        var response=new List<ProductResponseDto>();
        foreach (var product in products)
        {
            response.Add(new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Stock = product.Stock,
                CategoryId = product.CategoryId
            });
        
    }
        return response; //Devolvemos la lista de productos convertida a ProductResponseDto (solo son unos campos que queremos exponer al cliente, no toda la entidad completa)
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ProductCreateDto dto) //Metodo que recibe un producto desde el cuerpo de la petición (postman) y lo guarda en la base de datos (se cambio por un dto para no exponer el id que es autogenerado por la base de datos)
    {   var product = new Product
    {
        Name = dto.Name,
        Price = dto.Price,
        Stock = dto.Stock,
        CategoryId = dto.CategoryId
    };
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

        var response = new ProductResponseDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Stock = product.Stock,
            CategoryId = product.CategoryId
        };
            return Ok(response); //Lo que la API devuelve al cliente
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] ProductCreateDto dto) //Metodo que recibe un id por la ruta y un producto por el cuerpo de la petición ([FromBody]) para actualizar el producto correspondiente en la base de datos
    {   
        var existing = await _context.Products.FindAsync(id);
        if (existing == null) return NotFound(); //Si no encuentra el producto, devuelve un error 404
        // aquí actualizas los campos de existing con los valores de product
        existing.Name = dto.Name;
        existing.Price = dto.Price;
        existing.Stock = dto.Stock;
        existing.CategoryId = dto.CategoryId;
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
