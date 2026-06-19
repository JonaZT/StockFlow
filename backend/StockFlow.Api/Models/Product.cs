

namespace StockFlow.Api.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    //Relación con categorías (un producto pertenece a una categoría)
    public int CategoryId { get; set; } //Clave foránea para la categoría
}
