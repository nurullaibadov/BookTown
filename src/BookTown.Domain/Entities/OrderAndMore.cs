using BookTown.Domain.Common;
using BookTown.Domain.Enums;

namespace BookTown.Domain.Entities;

public class Order : BaseEntity
{
    public string OrderNumber { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; } = 0;
    public decimal ShippingAmount { get; set; } = 0;
    public decimal FinalAmount { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public PaymentMethod PaymentMethod { get; set; }
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
    public string ShippingAddress { get; set; } = string.Empty;
    public string ShippingCity { get; set; } = string.Empty;
    public string ShippingCountry { get; set; } = string.Empty;
    public string ShippingPostalCode { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string? TrackingNumber { get; set; }
    public DateTime? ShippedAt { get; set; }
    public DateTime? DeliveredAt { get; set; }

    // Navigation
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}

public class OrderItem : BaseEntity
{
    public int OrderId { get; set; }
    public int BookId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice => UnitPrice * Quantity;

    // Navigation
    public Order Order { get; set; } = null!;
    public Book Book { get; set; } = null!;
}

public class Review : BaseEntity
{
    public int BookId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public bool IsApproved { get; set; } = false;

    // Navigation
    public Book Book { get; set; } = null!;
}

public class WishlistItem : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public int BookId { get; set; }

    // Navigation
    public Book Book { get; set; } = null!;
}

public class CartItem : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public int BookId { get; set; }
    public int Quantity { get; set; } = 1;

    // Navigation
    public Book Book { get; set; } = null!;
}
