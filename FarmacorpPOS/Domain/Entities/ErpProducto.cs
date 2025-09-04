namespace Domain.Entities;


public class ErpProducto
{
public int IdProducto { get; set; }
public ExpProducto Producto { get; set; } = null!;


public decimal Costo { get; set; }
public string UniqueCodigo { get; set; } = null!; 
public DateTime FechaRegistro { get; set; }
public int Stock { get; set; }
}