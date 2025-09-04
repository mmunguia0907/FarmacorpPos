namespace Application.DTOs;

public record AsignarCategoriasDto(int IdProducto, IReadOnlyCollection<int> IdsCategorias);
