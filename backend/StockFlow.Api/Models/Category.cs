namespace StockFlow.Api.Models; //Los modelos representan las tablas de la base de datos

public class Category
{
    public int Id { get; set; } //Id autogenerado por la base de datos
    public string Name { get; set; } = string.Empty; //Nombre de la categoría, no puede ser nulo

    //Relación con productos (una categoría puede tener muchos productos)
    public List<Product> Products { get; set; } = new List<Product>(); //Inicializamos la lista de productos para evitar errores de referencia nula
}