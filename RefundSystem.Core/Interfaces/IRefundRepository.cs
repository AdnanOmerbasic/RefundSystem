using RefundSystem.Core.Entities;

namespace RefundSystem.Core.Interfaces;

public interface IRefundRepository
{
    Task AddRefundAsync(Refund refund);
}