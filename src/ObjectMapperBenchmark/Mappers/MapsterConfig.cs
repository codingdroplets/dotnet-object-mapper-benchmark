using Mapster;
using ObjectMapperBenchmark.Models;

namespace ObjectMapperBenchmark.Mappers;

public static class MapsterConfig
{
    public static void RegisterMappings()
    {
        TypeAdapterConfig<Order, OrderDto>.NewConfig();
        TypeAdapterConfig<OrderItem, OrderItemDto>.NewConfig();
        TypeAdapterConfig<Customer, CustomerDto>.NewConfig();
    }
}
