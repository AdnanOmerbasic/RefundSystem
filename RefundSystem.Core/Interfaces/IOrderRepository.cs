using RefundSystem.Core.Entities;

namespace RefundSystem.Core.Interfaces;

public interface IOrderRepository
{
    Task<Order?> GetOrderByIdAsync(int id);
}