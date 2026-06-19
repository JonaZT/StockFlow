namespace StockFlow.Api.DTOs; //namespace para que no sea visible de forma global y solo se use en el controlador de productos

public class ProductCreateDto
{
    // solo los campos que el cliente debe enviar al crear
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int CategoryId { get; set; }
}

public class ProductResponseDto  
{
    // los campos que la API devuelve al cliente
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int CategoryId { get; set; }
}