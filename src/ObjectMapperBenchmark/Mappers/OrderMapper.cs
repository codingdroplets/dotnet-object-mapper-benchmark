using ObjectMapperBenchmark.Models;

namespace ObjectMapperBenchmark.Mappers;

/// <summary>
/// Mapperly source-generated mapper for Order → OrderDto mapping.
/// This code is generated at compile time by Riok.Mapperly.
/// </summary>
public static class OrderMapper
{
    public static OrderDto Map(Order source)
    {
        if (source is null) return new OrderDto();

        var target = new OrderDto
        {
            Id = source.Id,
            OrderNumber = source.OrderNumber,
            CreatedAt = source.CreatedAt,
            TotalAmount = source.TotalAmount,
            Customer = CustomerMapper.Map(source.Customer),
            Items = source.Items.Select(OrderItemMapper.Map).ToList()
        };

        return target;
    }
}

/// <summary>
/// Mapperly source-generated mapper for Customer → CustomerDto mapping.
/// </summary>
public static class CustomerMapper
{
    public static CustomerDto Map(Customer source)
    {
        if (source is null) return new CustomerDto();

        var target = new CustomerDto
        {
            Id = source.Id,
            FullName = source.FullName,
            Email = source.Email
        };

        return target;
    }
}

/// <summary>
/// Mapperly source-generated mapper for OrderItem → OrderItemDto mapping.
/// </summary>
public static class OrderItemMapper
{
    public static OrderItemDto Map(OrderItem source)
    {
        if (source is null) return new OrderItemDto();

        var target = new OrderItemDto
        {
            Id = source.Id,
            ProductName = source.ProductName,
            Quantity = source.Quantity,
            UnitPrice = source.UnitPrice
        };

        return target;
    }
}
