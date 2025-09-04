namespace Domain.Entities;


public class VentaExpress
{
public int Id { get; set; }
public DateTime Fecha { get; set; }
public string? Cliente { get; set; }


public string? Producto { get; set; }
public string? UniqueProducto { get; set; } 


public int Cantidad { get; set; }
public decimal Precio { get; set; }
public decimal Descuento { get; set; }
public decimal Total { get; set; }



public int IdProducto { get; set; }
public ExpProducto ProductoRef { get; set; } = null!;
}