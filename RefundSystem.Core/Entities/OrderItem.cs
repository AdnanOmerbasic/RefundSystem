using RefundSystem.Core.Enums;

namespace RefundSystem.Core.Entities;

public class OrderItem
{
    public int Id { get; set; }
    public string Name { get; set; } =  string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public ItemStatus Status { get; set; }
}