using RefundSystem.Core.Entities;
using RefundSystem.Core.Enums;
using RefundSystem.Core.Interfaces;
using RefundSystem.Core.Services;
using Moq;

namespace RefundSystem.Tests;

public class RefundPossibleTests
{
    private readonly RefundService _refundService;

    // Setup order and refund test data
    private static Order CreateOrder() 
    {
        return new Order
        {
            Id = 1,
            CustomerId = 1,
            Status = OrderStatus.Delivered,
            DeliveredAt = new DateTime(2026, 4, 29),
            Items =
            [
                new OrderItem
                {
                    Id = 1,
                    Name = "Introduction to software quality book",
                    Price = 299.95m,
                    Quantity = 2,
                    Status = ItemStatus.Unused
                }
            ]
        };
    }

    private static Refund CreateRefund()
    {
        return new Refund
        {
            Id = 1,
            OrderId = 1,
            CreatedAt = new DateTime(2026, 4, 29),
            Items =
            [
                new RefundItem()
                {
                    Id = 1,
                    OrderItemId = 1,
                    Quantity = 1,
                }
            ]
        };
    }

    public RefundPossibleTests()
    {
        var orderRepository = new Mock<IOrderRepository>();
        var refundRepository = new Mock<IRefundRepository>();

        _refundService = new RefundService(orderRepository.Object, refundRepository.Object);
    }

    [Theory]
    [InlineData(ItemStatus.Defect, true)]
    [InlineData(ItemStatus.Unused, true)]
    [InlineData(ItemStatus.Used, false)]
    public void RefundPossible_ItemsNotUsed_ReturnsExpectedResult(ItemStatus status, bool expected)
    {
        // Arrange
        var order = CreateOrder();
        order.Items[0].Status = status;
        
        var refund = CreateRefund();

        // Act
        var result = _refundService.RefundPossible(order, refund);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void RefundPossible_OrderIsNull_ReturnsFalse()
    {
        // Arrange
        Order? order = null;
        var refund = CreateRefund();

        // Act
        var result = _refundService.RefundPossible(order, refund);

        // Assert
        Assert.False(result);
    }

    [Theory]
    [InlineData(OrderStatus.Created)]
    [InlineData(OrderStatus.Shipped)]
    [InlineData(OrderStatus.Refunded)]
    public void RefundPossible_OrderStatusNotDelivered_ReturnsFalse(OrderStatus status)
    {
        // Arrange
        var order = CreateOrder();
        order.Status = status;

        var refund = CreateRefund();

        // Act
        var result = _refundService.RefundPossible(order, refund);
        
        // Assert
        Assert.False(result);
    }

    [Fact]
    public void RefundPossible_NoItemsToRefund_ReturnsFalse()
    {
        // Arrange
        var order = CreateOrder();

        var refund = CreateRefund();
        refund.Items = [];

        // Act
        var result = _refundService.RefundPossible(order, refund);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void RefundPossible_OrderDeliveredAtIsNull_ReturnsFalse()
    {
        // Arrange
        var order = CreateOrder();
        order.DeliveredAt = null;

        var refund = CreateRefund();

        // Act
        var result = _refundService.RefundPossible(order, refund);

        // Assert
        Assert.False(result);
    }

    [Theory]
    [InlineData(29, true)]
    [InlineData(30, true)]
    [InlineData(31, false)]
    public void RefundPossible_RefundedWithin30Days_ReturnsExpectedResult(int daysAfterDelivered, bool expected)
    {
        // Arrange
        var order = CreateOrder();

        var refund = CreateRefund();
        refund.CreatedAt = order.DeliveredAt!.Value.AddDays(daysAfterDelivered);

        // Act
        var result = _refundService.RefundPossible(order, refund);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(2, true)]
    [InlineData(3, false)]
    public void RefundPossible_RefundItemsQuantityNotValid_ReturnsExpectedResult(int quantity, bool expected)
    {
        // Arrange
        var order = CreateOrder();

        var refund = CreateRefund();
        refund.Items[0].Quantity = quantity;
        
        // Act
        var result = _refundService.RefundPossible(order, refund);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void RefundPossible_RefundItemDoesNotMatchOrderItemId_ReturnsFalse()
    {
        // Arrange
        var order = CreateOrder();

        var refund = CreateRefund();
        refund.Items[0].OrderItemId = 10;

        // Act
        var result = _refundService.RefundPossible(order, refund);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void RefundPossible_RefundIsValid_ReturnsTrue()
    {
        // Arrange
        var order = CreateOrder();
        
        var refund = CreateRefund();

        // Act
        var result = _refundService.RefundPossible(order, refund);

        // Assert
        Assert.True(result);
    }
}