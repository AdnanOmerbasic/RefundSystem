using RefundSystem.Core.Enums;

namespace RefundSystem.Core.Entities;

public class Order
{
    public int Id {get; set;}
    public int CustomerId {get; set;}
    public List<OrderItem> Items { get; set; } = [];
    public decimal TotalPrice {get; set;}
    public OrderStatus Status {get; set;}
    public DateTime? DeliveredAt {get; set;}
}