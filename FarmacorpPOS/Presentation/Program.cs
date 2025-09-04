using Application.Policies;
using Application.Services;
using Application.Services.Interfaces;
using Infrastructure;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((ctx, cfg) =>
    {
        cfg.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
        cfg.AddEnvironmentVariables();
    })
    .ConfigureServices((ctx, services) =>
    {
        var configuration = ctx.Configuration;
        var cs = configuration.GetConnectionString("Default")!;
        Console.WriteLine($"Connection String: {cs}");
        services.AddDbContext<AppDbContext>(o => o.UseSqlServer(cs));

        // Infra
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddSingleton<IUniqueCodeGenerator, UniqueCodeGenerator>();

        // Policies
        var mode = configuration["BusinessMode"] ?? "Base";
        if (string.Equals(mode, "GanaMax", StringComparison.OrdinalIgnoreCase))
            services.AddSingleton<IBusinessPolicy, GanaMaxPolicy>();
        else
            services.AddSingleton<IBusinessPolicy, BasePolicy>();

        // Servicios
        services.AddScoped<IProductoService, ProductoService>();
    });

var host = builder.Build();

// Aplicar migraciones automáticamente
await using (var scope = host.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

Console.WriteLine("FARMACORP POS EXPRESS - DEMO\n");

await using (var scope = host.Services.CreateAsyncScope())
{
    var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

    // Crear tipo producto si no hay
    if (!uow.TiposProducto.Query().Any())
    {
        await uow.TiposProducto.AddAsync(new Domain.Entities.TipoProducto { Descripcion = "Medicamento" });
        await uow.SaveChangesAsync();
    }

    var tipoId = uow.TiposProducto.Query().First().IdTipoProducto;
    var svc = scope.ServiceProvider.GetRequiredService<IProductoService>();

    Console.WriteLine("Registrando producto ERP demo...");
    var idProd = await svc.RegistrarNuevoProductoErpAsync(new Application.DTOs.NuevoProductoErpDto(
        Nombre: "Paracetamol 500mg",
        Activo: true,
        FechaVencimiento: DateTime.UtcNow.AddYears(1),
        Observaciones: null,
        IdTipoProducto: tipoId,
        Costo: 10m,
        StockInicial: 100));

    Console.WriteLine($"Producto creado Id={idProd}");
    Console.WriteLine("Asignando codigo de barras...");
    await svc.AsignarCodigoBarrasAsync(idProd);

    Console.WriteLine("Creando categoria demo y asociando...");
    await uow.Categorias.AddAsync(new Domain.Entities.Categoria { Descripcion = "Analgésicos", Activo = true });
    await uow.SaveChangesAsync();
    var idCat = uow.Categorias.Query().First().IdCategoria;
    await svc.AsignarCategoriasAsync(new Application.DTOs.AsignarCategoriasDto(idProd, new[] { idCat }));

    Console.WriteLine("Registrando venta de 2 unidades...");
    var idVenta = await svc.RegistrarVentaAsync(new Application.DTOs.RegistrarVentaDto(idProd, 2, "Cliente Demo"));
    Console.WriteLine($"Venta registrada Id={idVenta}");
}

Console.WriteLine("Demo completada.");
