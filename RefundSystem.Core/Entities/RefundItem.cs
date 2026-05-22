using RefundSystem.Core.Enums;

namespace RefundSystem.Core.Entities;

public class RefundItem
{
    public int Id { get; set; }
    public int OrderItemId { get; set; }
    public int Quantity { get; set; }
}