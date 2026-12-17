using InventoryManagement.Application.DTOs;
using InventoryManagement.Application.Services;
using InventoryManagement.Domain.Enums;
using InventoryManagement.Domain.Exceptions;
using InventoryManagement.UnitTests.Fakes;

namespace InventoryManagement.UnitTests.Services;

public class InventoryServiceTests
{
    private readonly FakeInventoryRepository _repository;
    private readonly InventoryService _service;

    public InventoryServiceTests()
    {
        _repository = new FakeInventoryRepository();
        _service = new InventoryService(_repository);
    }

    [Fact]
    public async Task CrearProductoAsync_ConDatosValidos_CreaProductoYNormalizaSku()
    {
        var request = new CreateProductRequest(
            Sku: "  tec-001 ",
            Name: "Teclado Mecánico",
            Price: 79.99m,
            InitialStock: 15,
            MinimumStock: 5,
            Description: "Switch rojo");

        var resultado = await _service.CreateProductAsync(request);

        Assert.Equal("TEC-001", resultado.Sku);
        Assert.Equal("Teclado Mecánico", resultado.Name);
        Assert.Equal(15, resultado.CurrentStock);
        Assert.False(resultado.HasLowStock);
        Assert.Single(_repository.Products);
        Assert.Equal(1, _repository.SaveChangesCalls);
    }

    [Fact]
    public async Task CrearProductoAsync_ConSkuDuplicado_LanzaDomainException()
    {
        var initial = new CreateProductRequest("SKU-100", "Ratón", 25m, 10, 3);
        await _service.CreateProductAsync(initial);

        var duplicado = new CreateProductRequest("sku-100", "Ratón Inalámbrico", 35m, 5, 2);

        await Assert.ThrowsAsync<DomainException>(() => _service.CreateProductAsync(duplicado));
        Assert.Single(_repository.Products);
    }

    [Fact]
    public async Task RegistrarMovimientoAsync_EntradaValida_IncrementaStockYRegistraHistorial()
    {
        var product = await _service.CreateProductAsync(
            new CreateProductRequest("MON-24", "Monitor 24\"", 180m, 10, 4));

        var request = new RegisterMovementRequest(
            ProductId: product.Id,
            Type: MovementType.Entry,
            Quantity: 5,
            Reason: "Reposición proveedor");

        var response = await _service.RegisterMovementAsync(request);

        Assert.Equal(15, response.ResultingStock);
        Assert.False(response.LowStockAlert);
        Assert.Single(_repository.Movements);
        Assert.Equal(5, _repository.Movements[0].Quantity);
    }

    [Fact]
    public async Task RegistrarMovimientoAsync_SalidaQueDejaStockEnMinimo_ActivaAlertaStockBajo()
    {
        var producto = await _service.CreateProductAsync(
            new CreateProductRequest("USB-64", "Memoria USB 64GB", 12m, 10, 5));

        var request = new RegisterMovementRequest(
            ProductId: producto.Id,
            Type: MovementType.Exit,
            Quantity: 5,
            Reason: "Venta mostrador");

        var response = await _service.RegisterMovementAsync(request);

        Assert.Equal(5, response.ResultingStock);
        Assert.True(response.LowStockAlert);
    }

    [Fact]
    public async Task RegistrarMovimientoAsync_SalidaMayorAlStockActual_LanzaDomainException()
    {
        var producto = await _service.CreateProductAsync(
            new CreateProductRequest("CAB-HDMI", "Cable HDMI", 9.5m, 3, 2));

        var request = new RegisterMovementRequest(
            ProductId: producto.Id,
            Type: MovementType.Exit,
            Quantity: 4,
            Reason: "Pedido excesivo");

        await Assert.ThrowsAsync<DomainException>(() => _service.RegisterMovementAsync(request));
        Assert.Empty(_repository.Movements);
        Assert.Equal(3, _repository.Products[0].CurrentStock);
    }

    [Fact]
    public async Task ListarProductosStockBajoAsync_DevuelveSoloProductosActivosEnOdebajoDelMinimo()
    {
        await _service.CreateProductAsync(
            new CreateProductRequest("P-BAJO", "Producto Bajo", 10m, 2, 5));

        await _service.CreateProductAsync(
            new CreateProductRequest("P-OK", "Producto OK", 10m, 10, 5));

        await _service.CreateProductAsync(
            new CreateProductRequest("P-INACTIVO", "Producto Inactivo", 10m, 1, 5));
        _repository.Products[2].Deactivate();

        var alertas = await _service.ListLowStockProductsAsync();

        var item = Assert.Single(alertas);
        Assert.Equal("P-BAJO", item.Sku);
        Assert.True(item.HasLowStock);
    }
}
