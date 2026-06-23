namespace StockFlow.Api.DTOs;

public class MovementCreateDto
{
    public String Type { get; set; }= string.Empty; //Tipo de movimiento (entrada o salida), no puede ser nulo
    public int Quantity { get; set; } //Cantidad de productos que entran o salen del stock
    public int ProductId { get; set; } //Clave foránea para el producto al que se le hizo el movimiento
}

public class MovementResponseDto
{
    public int Id { get; set; }
    public String Type { get; set; }= string.Empty; //Tipo de movimiento (entrada o salida), no puede ser nulo
    public int Quantity { get; set; } //Cantidad de productos que entran o salen del stock
    public int ProductId { get; set; } //Clave foránea para el producto al que se le hizo el movimiento
    public DateTime Date { get; set; }= DateTime.UtcNow; //Fecha del movimiento, se asigna automáticamente al momento de crear el movimiento
}