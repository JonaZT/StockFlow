
namespace StockFlow.Api.Models;

    public class Movement
    {
        public int Id { get; set; }
        public String Type { get; set; }= string.Empty; //Tipo de movimiento (entrada o salida), no puede ser nulo
        public int Quantity { get; set; } //Cantidad de productos que entran o salen del stock
        public int ProductId { get; set; } //Clave foránea para el producto al que se le hizo el movimiento
        public DateTime Date { get; set; }= DateTime.UtcNow; //Fecha del movimiento, se asigna automáticamente al momento de crear el movimiento
        //Podria ser Now pero se recomienda usar UtcNow para evitar problemas de zona horaria
    }
