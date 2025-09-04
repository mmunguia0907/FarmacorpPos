namespace Domain.Entities;


public class TipoProducto
{
public int IdTipoProducto { get; set; }
public string Descripcion { get; set; } = null!;


public ICollection<ExpProducto> Productos { get; set; } = new List<ExpProducto>();
}