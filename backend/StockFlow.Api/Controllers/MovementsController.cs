using Microsoft.AspNetCore.Mvc;
using StockFlow.Api.Models;
using StockFlow.Api.Data;
using StockFlow.Api.DTOs; //Importamos el espacio de nombres donde se encuentran los DTOs (Data Transfer Objects) para no exponer la entidad completa en las respuestas de la API

namespace StockFlow.Api.Controllers; //Los controllers manejan peticiones


[ApiController] //Para indicar que esta clase es un controlador de API
[Route("[controller]")] //Para ruta base
public class MovementsController : ControllerBase
{
    private readonly AppDbContext _context; //Inyección de dependencias para acceder a la base de datos

    public MovementsController(AppDbContext context) //Constructor que recibe la conexion de la base de datos
    {
        _context = context; //Asignamos el contexto a una variable local para usarlo en los métodos del controlador
    }

    [HttpGet(Name = "GetAllMovements")] 
    public IEnumerable<MovementResponseDto> Get() 
    {
        var movements = _context.Movements.ToList(); //Obtenemos la lista de productos de la base de datos
        // Convertimos la lista de productos a una lista de ProductResponseDto para no exponer

        var response=new List<MovementResponseDto>(); 
        foreach (var mov in movements)
        {
            response.Add(new MovementResponseDto
            {
                Id = mov.Id,
                Type = mov.Type,
                Quantity = mov.Quantity,
                ProductId = mov.ProductId,
                Date = mov.Date
            });
        }
        return response; //Devolvemos la lista de movs convertida a MovementsResponseDto (solo son unos campos que queremos exponer al cliente, no toda la entidad completa)
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] MovementCreateDto dto) //Metodo que recibe un producto por el cuerpo de la petición ([FromBody]) y lo guarda en la base de datos
    {   
        var existing= await _context.Products.FindAsync(dto.ProductId);
        if (existing==null)
        {
            return NotFound(); //Si no encuentra el producto, devuelve un error 404    
        }
        var movement = new Movement
        {
            
            Type = dto.Type,
            Quantity = dto.Quantity,
            ProductId = dto.ProductId, //Clave foránea para buscar el producto al que se le hizo el movimiento
            Date = DateTime.UtcNow
        };
 
        _context.Movements.Add(movement); //Agregamos el movimiento a la base de datos
        if (movement.Type.ToLower() == "in")
        {
            existing.Stock += movement.Quantity; //Si es un movimiento de entrada, sumamos la cantidad al stock del producto
        }
        else if (movement.Type.ToLower() == "out")
        {
            if (existing.Stock < movement.Quantity)
            {
                return BadRequest("Not enough stock for this movement."); //Si es un movimiento de salida y no hay suficiente stock, devuelve un error 400
            }
            existing.Stock -= movement.Quantity; //Si es un movimiento de salida, restamos la cantidad al stock del producto
        }
        else
        {
            return BadRequest("Invalid movement type. Must be 'IN' or 'OUT'."); //Si el tipo de movimiento no es válido, devuelve un error 400
        }
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = movement.Id }, movement); //Devuelve un 201 indicando que el movimiento fue creado exitosamente y devuelve el movimiento creado
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id) //Metodo que recibe un id por la ruta y devuelve el producto correspondiente
    {
        var movement = await _context.Movements.FindAsync(id); //Busca el producto en la base de datos por su id
        if (movement == null) //Si no encuentra el producto, devuelve un error 404
        {
            return NotFound();
        }

        var response = new MovementResponseDto
        {
            Id = movement.Id,
            Type = movement.Type,
            Quantity = movement.Quantity,
            ProductId = movement.ProductId,
            Date = movement.Date
        };
            return Ok(response); //Lo que la API devuelve al cliente
    }

    //Modificar movimientos no es lo ideal, pero se implementa para fines de aprendizaje. En un caso real, lo ideal sería eliminar el movimiento incorrecto y crear uno nuevo con los datos correctos, para mantener un historial de movimientos más preciso.
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] MovementCreateDto dto) //IActionResult es para devolver codigos de estado
    {   
        var existing = await _context.Movements.FindAsync(id);
        if (existing == null) return NotFound(); //Si no encuentra el movement, devuelve un error 404
        // aquí actualizas los campos de existing con los valores de 
        existing.Type = dto.Type;
    
        await _context.SaveChangesAsync();

        return NoContent(); //Devuelve un 204 indicando que la actualización fue exitosa pero no hay contenido para devolver
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {   
        var movement=await _context.Movements.FindAsync(id);
        if (movement == null) return NotFound(); //Si no encuentra el movement, devuelve un error 404
        _context.Movements.Remove(movement); //Elimina el movement de la base de datos
        await _context.SaveChangesAsync(); //Guarda los cambios en la base de datos

        return NoContent(); //Devuelve un 204 indicando que la eliminación fue exitosa pero no hay contenido para devolver
    }

}
