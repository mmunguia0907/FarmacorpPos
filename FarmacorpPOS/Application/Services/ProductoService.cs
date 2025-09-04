using Application.DTOs;
using Application.Services.Interfaces;
using Application.Policies;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Interfaces;



namespace Application.Services;

public class ProductoService : IProductoService
{
    private readonly IUnitOfWork _uow;
    private readonly IUniqueCodeGenerator _codes;
    private readonly IBusinessPolicy _policy;

    public ProductoService(IUnitOfWork uow, IUniqueCodeGenerator codes, IBusinessPolicy policy)
    {
        _uow = uow;
        _codes = codes;
        _policy = policy;
    }

    public async Task<int> RegistrarNuevoProductoErpAsync(NuevoProductoErpDto dto, CancellationToken ct = default)
    {
        // Precio = costo * (1 + margen)
        var precio = Math.Round(dto.Costo * (1 + _policy.PriceMargin()), 2);

        var exp = new ExpProducto
        {
            Nombre = dto.Nombre,
            Activo = dto.Activo,
            FechaVencimiento = dto.FechaVencimiento,
            Observaciones = dto.Observaciones,
            IdTipoProducto = dto.IdTipoProducto,
            Precio = precio
        };
        await _uow.Productos.AddAsync(exp, ct);
        await _uow.SaveChangesAsync(ct); 

        var erp = new ErpProducto
        {
            IdProducto = exp.IdProducto,
            Costo = dto.Costo,
            UniqueCodigo = _codes.NewProductCode(),
            FechaRegistro = DateTime.UtcNow,
            Stock = dto.StockInicial
        };
        await _uow.ErpProductos.AddAsync(erp, ct);
        await _uow.SaveChangesAsync(ct);

        return exp.IdProducto;
    }

    public async Task<int> AsignarCodigoBarrasAsync(int idProducto, CancellationToken ct = default)
    {
        var prod = await _uow.Productos.GetByIdAsync(idProducto, ct)
                   ?? throw new InvalidOperationException($"Producto {idProducto} no existe");

        var cod = new CodigoBarra
        {
            IdProducto = prod.IdProducto,
            UniqueCodigo = _codes.NewBarcode(),
            Activo = true
        };

        await _uow.CodigosBarras.AddAsync(cod, ct);
        await _uow.SaveChangesAsync(ct);
        return cod.IdCodigoBarra;
    }

    public async Task AsignarCategoriasAsync(AsignarCategoriasDto dto, CancellationToken ct = default)
    {
        var existentes = await _uow.ProductosCategorias
            .Query(pc => pc.IdProducto == dto.IdProducto)
            .Select(pc => pc.IdCategoria)
            .ToListAsync(ct);

        var nuevas = dto.IdsCategorias.Except(existentes);
        foreach (var idCat in nuevas)
        {
            await _uow.ProductosCategorias.AddAsync(new ProductoCategoria
            {
                IdProducto = dto.IdProducto,
                IdCategoria = idCat,
                FechaCreacion = DateTime.UtcNow
            }, ct);
        }
        await _uow.SaveChangesAsync(ct);
    }

    public async Task<int> RegistrarVentaAsync(RegistrarVentaDto dto, CancellationToken ct = default)
    {
        var prod = await _uow.Productos
            .Query(p => p.IdProducto == dto.IdProducto, includeProps: nameof(ExpProducto.ErpProducto))
            .FirstOrDefaultAsync(ct)
            ?? throw new InvalidOperationException("Producto no encontrado");

        var erp = prod.ErpProducto ?? throw new InvalidOperationException("Producto sin registro ERP");

        // Regla 4 (stock) y GanaMax (mínimo post venta)
        if (erp.Stock <= 0 || erp.Stock < dto.Cantidad)
            throw new InvalidOperationException("Stock insuficiente");

        var minPost = _policy.MinStockAfterSale();
        if (minPost.HasValue && (erp.Stock - dto.Cantidad) < minPost.Value)
            throw new InvalidOperationException($"Regla GanaMax: stock remanente debe ser ≥ {minPost.Value}");

        // Regla 3: descuento si una sola categoria
        var catCount = await _uow.ProductosCategorias
                          .Query(pc => pc.IdProducto == prod.IdProducto)
                          .CountAsync(ct);
        var descuentoRate = (catCount == 1) ? _policy.DiscountSingleCategory() : 0m;

        var precioUnit = prod.Precio;
        var subtotal = precioUnit * dto.Cantidad;
        var descuento = Math.Round(subtotal * descuentoRate, 2);
        var total = Math.Round(subtotal - descuento, 2);

        var venta = new VentaExpress
        {
            Fecha = DateTime.UtcNow,
            Cliente = dto.Cliente,
            Producto = prod.Nombre,
            UniqueProducto = erp.UniqueCodigo, // Regla de negocio 2
            Cantidad = dto.Cantidad,
            Precio = precioUnit,
            Descuento = descuento,
            Total = total,
            IdProducto = prod.IdProducto
        };

        await _uow.Ventas.AddAsync(venta, ct);

        // Actualizar stock (Regla 5)
        erp.Stock -= dto.Cantidad;
        _uow.ErpProductos.Update(erp);

        await _uow.SaveChangesAsync(ct);
        return venta.Id;
    }
}
