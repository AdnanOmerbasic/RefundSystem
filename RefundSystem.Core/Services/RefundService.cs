using RefundSystem.Core.Entities;
using RefundSystem.Core.Enums;
using RefundSystem.Core.Interfaces;

namespace RefundSystem.Core.Services;

public class RefundService : IRefundService
{
    private readonly IRefundRepository _refundRepository;
    private readonly IOrderRepository _orderRepository;

    public RefundService(IOrderRepository orderRepository, IRefundRepository refundRepository)
    {
        _orderRepository = orderRepository;
        _refundRepository = refundRepository;
    }

    public async Task<RefundStatus> CreateRefundAsync(Refund refund)
    {
        var findOrder = await _orderRepository.GetOrderByIdAsync(refund.OrderId);

        if (!RefundPossible(findOrder, refund))
        {
            var rejected = refund.Status = RefundStatus.Rejected;
            return rejected;
        }

        refund.TotalPrice = CalculateRefundTotalPrice(findOrder!, refund);
        refund.Status = RefundStatus.Approved;
        await _refundRepository.AddRefundAsync(refund);

        return refund.Status;
    }

    public bool RefundPossible(Order? order, Refund refund)
    {
        if (order == null)
        {
            return false;
        }

        if (order.Status != OrderStatus.Delivered)
        {
            return false;
        }

        if (!refund.Items.Any())
        {
            return false;
        }

        if (order.DeliveredAt == null)
        {
            return false;
        }
        
        if (refund.CreatedAt > order.DeliveredAt.Value.AddDays(30))
        {
            return false;
        }

        var refundOrder = refund.Items.All(refundItems =>
        {
            var orderItems = order.Items.FirstOrDefault(x => x.Id == refundItems.OrderItemId);

            return orderItems != null && orderItems.Status != ItemStatus.Used
                   && refundItems.Quantity > 0 && refundItems.Quantity <= orderItems.Quantity;
        });

        return refundOrder;
    }

    public decimal CalculateRefundTotalPrice(Order order, Refund refund)
    {
        decimal totalRefundPrice = 0;

        foreach (var refundItems in refund.Items)
        {
            var orderItems = order.Items.FirstOrDefault(x => x.Id == refundItems.OrderItemId);

            if (orderItems == null)
            {
                throw new ArgumentException("Refund Items not found");
            }

            if (refundItems.Quantity < 1)
            {
                throw new ArgumentException("Refund quantity must be greater than zero");
            }

            if (refundItems.Quantity > orderItems.Quantity)
            {
                throw new ArgumentException("Refund quantity can not be more than order quantity");
            }

            totalRefundPrice += orderItems.Status switch
            {
                ItemStatus.Unused => orderItems.Price * refundItems.Quantity,
                ItemStatus.Defect => orderItems.Price * refundItems.Quantity,
                ItemStatus.Used => throw new ArgumentException("Used items can't be refunded"),
                _ => throw new ArgumentException("Invalid items status")
            };
        }

        return totalRefundPrice;
    }
}