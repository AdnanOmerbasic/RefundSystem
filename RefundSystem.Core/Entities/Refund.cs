using RefundSystem.Core.Enums;

namespace RefundSystem.Core.Entities;

public class Refund
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public List<RefundItem> Items { get; set; } = [];
    public decimal TotalPrice { get; set; }
    public RefundStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}