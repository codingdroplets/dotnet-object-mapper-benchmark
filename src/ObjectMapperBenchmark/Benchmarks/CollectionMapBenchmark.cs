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
public class CollectionMapBenchmark
{
    private List<Order> _orders = null!;
    private IMapper _autoMapper = null!;

    [GlobalSetup]
    public void GlobalSetup()
    {
        // Initialize AutoMapper
        var mapperConfig = new MapperConfiguration(c => c.AddProfile<AutoMapperProfile>());
        _autoMapper = new Mapper(mapperConfig);

        // Initialize Mapster
        TypeAdapterConfig<Order, OrderDto>.NewConfig();

        // Create test data - 100 orders
        _orders = CreateTestOrders(100);
    }

    [Benchmark(Baseline = true)]
    public List<OrderDto> MapWithAutoMapper()
    {
        return _autoMapper.Map<List<OrderDto>>(_orders);
    }

    [Benchmark]
    public List<OrderDto> MapWithMapster()
    {
        return _orders.Adapt<List<OrderDto>>();
    }

    [Benchmark]
    public List<OrderDto> MapWithMapperly()
    {
        return _orders.Select(OrderMapper.Map).ToList();
    }

    [Benchmark]
    public List<OrderDto> MapWithFusionMapper()
    {
        return _orders.Map().To<List<OrderDto>>();
    }

    private List<Order> CreateTestOrders(int count)
    {
        var orders = new List<Order>(count);
        for (int i = 1; i <= count; i++)
        {
            orders.Add(new Order
            {
                Id = i,
                OrderNumber = $"ORD-2026-{i:D4}",
                CreatedAt = DateTime.UtcNow.AddMinutes(-i),
                TotalAmount = 100.00m + i,
                Customer = new Customer
                {
                    Id = i % 50 + 100,
                    FullName = $"Customer {i % 50 + 1}",
                    Email = $"customer{i % 50 + 1}@example.com"
                },
                Items = new List<OrderItem>
                {
                    new OrderItem { Id = i * 10 + 1, ProductName = $"Product {i * 10 + 1}", Quantity = i % 5 + 1, UnitPrice = 19.99m },
                    new OrderItem { Id = i * 10 + 2, ProductName = $"Product {i * 10 + 2}", Quantity = i % 3 + 1, UnitPrice = 29.99m },
                    new OrderItem { Id = i * 10 + 3, ProductName = $"Product {i * 10 + 3}", Quantity = i % 2 + 1, UnitPrice = 39.99m }
                }
            });
        }

        return orders;
    }
}
