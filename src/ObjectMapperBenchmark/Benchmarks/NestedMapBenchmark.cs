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
public class NestedMapBenchmark
{
    private Order _order = null!;
    private IMapper _autoMapper = null!;

    [GlobalSetup]
    public void GlobalSetup()
    {
        // Initialize AutoMapper
        var mapperConfig = new MapperConfiguration(c => c.AddProfile<AutoMapperProfile>());
        _autoMapper = new Mapper(mapperConfig);

        // Initialize Mapster
        TypeAdapterConfig<Order, OrderDto>.NewConfig();

        // Create test data - complex nested Order with Customer + 5 OrderItems
        _order = CreateComplexOrder();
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

    private Order CreateComplexOrder()
    {
        var order = new Order
        {
            Id = 999,
            OrderNumber = "ORD-NESTED-001",
            CreatedAt = DateTime.UtcNow,
            TotalAmount = 599.99m,
            Customer = new Customer
            {
                Id = 888,
                FullName = "Jane Smith-Wellington",
                Email = "jane.smith@enterprise.com"
            },
            Items = new List<OrderItem>
            {
                new OrderItem { Id = 1001, ProductName = "Enterprise Widget Pro", Quantity = 2, UnitPrice = 99.99m },
                new OrderItem { Id = 1002, ProductName = "Enterprise Widget Lite", Quantity = 1, UnitPrice = 49.99m },
                new OrderItem { Id = 1003, ProductName = "Enterprise Add-on Pack", Quantity = 3, UnitPrice = 33.33m },
                new OrderItem { Id = 1004, ProductName = "Enterprise Support License", Quantity = 1, UnitPrice = 199.99m },
                new OrderItem { Id = 1005, ProductName = "Enterprise Training Pack", Quantity = 1, UnitPrice = 99.99m }
            }
        };

        return order;
    }
}
