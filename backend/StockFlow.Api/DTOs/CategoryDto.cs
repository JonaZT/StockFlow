namespace StockFlow.Api.DTOs; //namespace para que no sea visible de forma global y solo se use en el controlador de productos

public class CategoryCreateDto
{
    // solo los campos que el cliente debe enviar al crear
    public string Name { get; set; } = string.Empty; //Nombre de la categoría, no puede ser nulo

    //Relación con productos (una categoría puede tener muchos productos)
    //public List<Product> Products { get; set; } = new List<Product>(); //Inicializamos la lista de productos para evitar errores de referencia nula
}

public class CategoryResponseDto  
{
    // los campos que la API devuelve al cliente 
    public int Id { get; set; } //Id autogenerado por la base de datos
    public string Name { get; set; } = string.Empty; //Nombre de la categoría, no puede ser nulo
    //Relación con productos (una categoría puede tener muchos productos)
    //public List<Product> Products { get; set; } = new List<Product>(); //Inicializamos la lista de productos para evitar errores de referencia nula
}