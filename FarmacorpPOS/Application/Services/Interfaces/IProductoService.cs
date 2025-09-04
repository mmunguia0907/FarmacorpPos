using Application.DTOs;

namespace Application.Services.Interfaces;

public interface IProductoService
{
    Task<int> RegistrarNuevoProductoErpAsync(NuevoProductoErpDto dto, CancellationToken ct = default);
    Task<int> AsignarCodigoBarrasAsync(int idProducto, CancellationToken ct = default);
    Task AsignarCategoriasAsync(AsignarCategoriasDto dto, CancellationToken ct = default);
    Task<int> RegistrarVentaAsync(RegistrarVentaDto dto, CancellationToken ct = default);
}
