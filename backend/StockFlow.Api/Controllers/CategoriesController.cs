using Microsoft.AspNetCore.Mvc;
using StockFlow.Api.Models;
using StockFlow.Api.Data;
using StockFlow.Api.DTOs; //Importamos el espacio de nombres donde se encuentran los DTOs (Data Transfer Objects) para no exponer la entidad completa en las respuestas de la API

namespace StockFlow.Api.Controllers; //Los controllers manejan peticiones


[ApiController] //Para indicar que esta clase es un controlador de API
[Route("[controller]")] //Para ruta base
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _context; //Inyección de dependencias para acceder a la base de datos

    public CategoriesController(AppDbContext context) //Constructor que recibe la conexion de la base de datos
    {
        _context = context; //Asignamos el contexto a una variable local para usarlo en los métodos del controlador
    }

    [HttpGet(Name = "GetAllCategories")] //Le cambiamos el nombre a GetAllCategories para que no haya conflicto con el método Get del controlador de productos
    public IEnumerable<CategoryResponseDto> Get() 
    {
        var categories = _context.Categories.ToList(); //Obtenemos la lista de categorías de la base de datos
        // Convertimos la lista de categ a una lista de CategoryResponseDto para no exponer
        var response=new List<CategoryResponseDto>();
        foreach (var category in categories)
        {
            response.Add(new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name,
                
            });
        
    }
        return response; //Devolvemos la lista de productos convertida a ProductResponseDto (solo son unos campos que queremos exponer al cliente, no toda la entidad completa)
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CategoryCreateDto dto) //Metodo que recibe un producto desde el cuerpo de la petición (postman) y lo guarda en la base de datos (se cambio por un dto para no exponer el id que es autogenerado por la base de datos)
    {   var category = new Category
    {
        Name = dto.Name,
        
    };
        _context.Categories.Add(category); 
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = category.Id }, category); 
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id) //Metodo que recibe un id por la ruta y devuelve el producto correspondiente
    {
        var category = await _context.Categories.FindAsync(id); //Busca el producto en la base de datos por su id
        if (category == null) //Si no encuentra el producto, devuelve un error 404
        {
            return NotFound();
        }

        var response = new CategoryResponseDto
        {
            Id = category.Id,
            Name = category.Name,
        };
            return Ok(response); //Lo que la API devuelve al cliente
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] CategoryCreateDto dto) //Metodo que recibe un id por la ruta y un producto por el cuerpo de la petición ([FromBody]) para actualizar el producto correspondiente en la base de datos
    {   
        var existing = await _context.Categories.FindAsync(id);
        if (existing == null) return NotFound(); //Si no encuentra el producto, devuelve un error 404
        // aquí actualizas los campos de existing con los valores de product
        existing.Name = dto.Name;
        
        await _context.SaveChangesAsync();

        return NoContent(); //Devuelve un 204 indicando que la actualización fue exitosa pero no hay contenido para devolver
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {   
        var category=await _context.Categories.FindAsync(id);
        if (category == null) return NotFound(); //Si no encuentra el producto, devuelve un error 404
        _context.Categories.Remove(category); //Elimina el producto de la base de datos
        await _context.SaveChangesAsync(); //Guarda los cambios en la base de datos

        return NoContent(); //Devuelve un 204 indicando que la eliminación fue exitosa pero no hay contenido para devolver
    }

}
