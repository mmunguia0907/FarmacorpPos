namespace Application.DTOs;

public record NuevoProductoErpDto(
    string Nombre,
    bool Activo,
    DateTime? FechaVencimiento,
    string? Observaciones,
    int IdTipoProducto,
    decimal Costo,
    int StockInicial);
