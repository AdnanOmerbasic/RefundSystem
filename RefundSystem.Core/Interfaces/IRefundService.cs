using RefundSystem.Core.Entities;
using RefundSystem.Core.Enums;

namespace RefundSystem.Core.Interfaces;

public interface IRefundService
{
    Task<RefundStatus> CreateRefundAsync(Refund refund);
    bool RefundPossible(Order? order, Refund refund);
    decimal CalculateRefundTotalPrice(Order order, Refund refund);
}