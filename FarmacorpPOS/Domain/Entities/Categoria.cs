namespace Domain.Entities;


public class Categoria
{
public int IdCategoria { get; set; }
public string Descripcion { get; set; } = null!;
public bool Activo { get; set; }


public int? IdCategoriaPadre { get; set; }
public Categoria? CategoriaPadre { get; set; }
public ICollection<Categoria> Hijos { get; set; } = new List<Categoria>();


public ICollection<ProductoCategoria> ProductosCategorias { get; set; } = new List<ProductoCategoria>();
}