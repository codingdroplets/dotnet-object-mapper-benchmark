using AutoMapper;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using FusionMapper;
using Mapster;
using ObjectMapperBenchmark.Mappers;
using ObjectMapperBenchmark.Models;

namespace ObjectMapperBenchmark.Benchmarks;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
public class SimpleMapBenchmark
{
    private Order _order = null!;
    private IMapper _autoMapper = null!;

    [GlobalSetup]
    public void GlobalSetup()
    {
        // Initialize AutoMapper
        var mapperConfig = new MapperConfiguration(c => c.AddProfile<AutoMapperProfile>());
        _autoMapper = new Mapper(mapperConfig);

        // Initialize Mapster (register global mappings)
        TypeAdapterConfig<Order, OrderDto>.NewConfig();

        // Create test data
        _order = CreateTestOrder();
    }

    [Benchmark(Baseline = true)]
    public OrderDto MapWithAutoMapper()
    {
        return _autoMapper.Map<OrderDto>(_order);
    }

    [Benchmark]
    public OrderDto MapWithMapster()
    {
        return _order.Adapt<OrderDto>();
    }

    [Benchmark]
    public OrderDto MapWithMapperly()
    {
        return OrderMapper.Map(_order);
    }

    [Benchmark]
    public OrderDto MapWithFusionMapper()
    {
        return _order.Map().To<OrderDto>();
    }

    private Order CreateTestOrder()
    {
        var order = new Order
        {
            Id = 1,
            OrderNumber = "ORD-2026-001",
            CreatedAt = DateTime.UtcNow,
            TotalAmount = 299.99m,
            Customer = new Customer
            {
                Id = 100,
                FullName = "John Doe",
                Email = "john.doe@example.com"
            },
            Items = new List<OrderItem>
            {
                new OrderItem { Id = 1, ProductName = "Widget A", Quantity = 2, UnitPrice = 49.99m },
                new OrderItem { Id = 2, ProductName = "Widget B", Quantity = 1, UnitPrice = 99.99m },
                new OrderItem { Id = 3, ProductName = "Widget C", Quantity = 3, UnitPrice = 33.33m }
            }
        };

        return order;
    }
}
