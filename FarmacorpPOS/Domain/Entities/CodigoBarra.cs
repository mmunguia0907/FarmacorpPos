namespace Domain.Entities;


public class CodigoBarra
{
public int IdCodigoBarra { get; set; }
public string UniqueCodigo { get; set; } = null!;
public bool Activo { get; set; }


public int IdProducto { get; set; }
public ExpProducto Producto { get; set; } = null!;
}