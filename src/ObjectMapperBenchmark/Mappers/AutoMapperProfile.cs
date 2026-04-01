using AutoMapper;
using ObjectMapperBenchmark.Models;

namespace ObjectMapperBenchmark.Mappers;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<Order, OrderDto>();
        CreateMap<OrderItem, OrderItemDto>();
        CreateMap<Customer, CustomerDto>();
    }
}
