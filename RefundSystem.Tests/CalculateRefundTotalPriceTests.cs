using Moq;
using RefundSystem.Core.Entities;
using RefundSystem.Core.Enums;
using RefundSystem.Core.Interfaces;
using RefundSystem.Core.Services;

namespace RefundSystem.Tests;

public class CalculateRefundTotalPriceTests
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

    public CalculateRefundTotalPriceTests()
    {
        var orderRepository = new Mock<IOrderRepository>();
        var refundRepository = new Mock<IRefundRepository>();

        _refundService = new RefundService(orderRepository.Object, refundRepository.Object);
    }

    // Edge coverage testcases
    [Fact]
    public void CalculateRefundTotalPrice_NoItemsToRefund_ReturnsZero()
    {
        // Arrange
        var order = CreateOrder();

        var refund = CreateRefund();
        refund.Items = [];

        // Act
        var result = _refundService.CalculateRefundTotalPrice(order, refund);

        // Assert
        Assert.Equal(0, result);
    }

    [Fact]
    public void CalculateRefundTotalPrice_OrderItemDoesNotExist_ThrowsArgumentException()
    {
        // Arrange
        var order = CreateOrder();

        var refund = CreateRefund();
        refund.Items[0].OrderItemId = 10;

        // Assert
        Assert.Throws<ArgumentException>(() => _refundService.CalculateRefundTotalPrice(order, refund));
    }

    [Fact]
    public void CalculateRefundTotalPrice_QuantityIsLessThanOne_ThrowsArgumentException()
    {
        // Arrange
        var order = CreateOrder();

        var refund = CreateRefund();
        refund.Items[0].Quantity = 0;

        // Assert
        Assert.Throws<ArgumentException>(() => _refundService.CalculateRefundTotalPrice(order, refund));
    }

    [Fact]
    public void CalculateRefundTotalPrice_QuantityIsGreaterThanOrderItemQuantity_ThrowsArgumentException()
    {
        // Arrange
        var order = CreateOrder();

        var refund = CreateRefund();
        refund.Items[0].Quantity = 3;

        // Assert
        Assert.Throws<ArgumentException>(() => _refundService.CalculateRefundTotalPrice(order, refund));
    }

    [Fact]
    public void CalculateRefundTotalPrice_ItemStatusUnused_ReturnsTotalRefund()
    {
        // Arrange
        var order = CreateOrder();
        order.Items[0].Status = ItemStatus.Unused;

        var refund = CreateRefund();

        // Act
        var result = _refundService.CalculateRefundTotalPrice(order, refund);

        // Assert
        Assert.Equal(299.95m, result);
    }

    [Fact]
    public void CalculateRefundTotalPrice_ItemStatusDefect_ReturnsTotalRefund()
    {
        // Arrange
        var order = CreateOrder();
        order.Items[0].Status = ItemStatus.Defect;

        var refund = CreateRefund();

        // Act
        var result = _refundService.CalculateRefundTotalPrice(order, refund);

        // Assert
        Assert.Equal(299.95m, result);
    }

    [Fact]
    public void CalculateRefundTotalPrice_ItemStatusUsed_ThrowsArgumentException()
    {
        // Arrange
        var order = CreateOrder();
        order.Items[0].Status = ItemStatus.Used;

        var refund = CreateRefund();

        // Assert
        Assert.Throws<ArgumentException>(() => _refundService.CalculateRefundTotalPrice(order, refund));
    }

    [Fact]
    public void CalculateRefundTotalPrice_InvalidItemStatus_ThrowsArgumentException()
    {
        // Arrange
        var order = CreateOrder();
        order.Items[0].Status = (ItemStatus)67;

        var refund = CreateRefund();

        // Assert
        Assert.Throws<ArgumentException>(() => _refundService.CalculateRefundTotalPrice(order, refund));
    }

    [Fact]
    public void CalculateRefundTotalPrice_TwoValidRefundItems_ReturnsTotalRefund()
    {
        // Arrange
        var order = CreateOrder();
        order.Items.Add(new OrderItem
        {
            Id = 2,
            Name = "Whitebox",
            Price = 100.05m,
            Quantity = 1,
            Status = ItemStatus.Defect
        });

        var refund = CreateRefund();
        refund.Items.Add(new RefundItem
        {
            Id = 2,
            OrderItemId = 2,
            Quantity = 1,
        });

        // Act
        var result = _refundService.CalculateRefundTotalPrice(order, refund);
        
        // Assert
        Assert.Equal(400m, result);
    }

    [Fact]
    public void CalculateRefundTotalPrice_SecondRefundItemQuantityInvalid_ThrowsArgumentException()
    {
        // Arrange
        var order = CreateOrder();
        order.Items.Add(new OrderItem
        {
            Id = 2,
            Name = "Whitebox",
            Price = 9.01m,
            Quantity = 1,
            Status = ItemStatus.Defect
        });
        
        var refund = CreateRefund();
        refund.Items.Add(new RefundItem
        {
            Id = 2,
            OrderItemId = 2,
            Quantity = 2,
        });
        
        // Assert
        Assert.Throws<ArgumentException>(() => _refundService.CalculateRefundTotalPrice(order, refund));
    }
}