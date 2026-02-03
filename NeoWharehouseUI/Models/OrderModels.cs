namespace NeoWharehouseUI.Models
{
    public class OrderDto
    {
        public long Id { get; set; }
        public long? CustomerId { get; set; }
        public long SupplierId { get; set; }
        public string? SupplierName { get; set; }
        public DateTime OrderDate { get; set; }
        public string? CustomerEmail { get; set; }
        public AddressDto BillingAddress { get; set; }
        public AddressDto? DeliveryAddress { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public decimal TotalAmount { get; set; }
        public List<OrderItemDto>? OrderItems { get; set; }
    }

    public class CreateOrderDto
    {
        public long? CustomerId { get; set; }
        public long SupplierId { get; set; }
        public DateTime OrderDate { get; set; }
        public string? CustomerEmail { get; set; }
        public AddressDto BillingAddress { get; set; }
        public AddressDto? DeliveryAddress { get; set; }
        public OrderStatus OrderStatus { get; set; }
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "At least one order item is required.")]
        public List<CreateOrderItemDto> OrderItems { get; set; } = new();
    }

    public class UpdateOrderDto
    {
        public long? CustomerId { get; set; }
        public long SupplierId { get; set; }
        public DateTime OrderDate { get; set; }
        public string? CustomerEmail { get; set; }
        public AddressDto BillingAddress { get; set; }
        public AddressDto? DeliveryAddress { get; set; }
        public OrderStatus OrderStatus { get; set; }
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "At least one order item is required.")]
        public List<CreateOrderItemDto> OrderItems { get; set; } = new();
    }

    public class OrderItemDto
    {
        public long Id { get; set; }
        public long ProductId { get; set; }
        public string? ProductName { get; set; }
        public Guid ProductCode { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal LineTotal { get; set; }
    }

    public class CreateOrderItemDto
    {
        public long ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }

    public enum OrderStatus
    {
        Pending = 0,
        Confirmed = 1,
        Shipped = 2,
        Delivered = 3
    }

    public class AddressDto
    {
        // Make Street nullable so client-side required metadata is not emitted.
        // Server-side validators enforce required where appropriate.
        public string? Street { get; set; }
        public string? City { get; set; }
        public string? County { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }
    }
}