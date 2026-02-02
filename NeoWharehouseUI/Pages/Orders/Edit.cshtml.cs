using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NeoWharehouseUI.Models;
using NeoWharehouseUI.Services;

namespace NeoWharehouseUI.Pages.Orders
{
    public class EditModel : PageModel
    {
        private readonly OrderService _orderService;
        private readonly SupplierService _supplierService;
        private readonly ProductService _productService;
        private readonly CustomerService _customerService;

        public EditModel(OrderService orderService, SupplierService supplierService, ProductService productService, CustomerService customerService)
        {
            _orderService = orderService;
            _supplierService = supplierService;
            _productService = productService;
            _customerService = customerService;
        }

        [BindProperty]
        public UpdateOrderDto Order { get; set; } = new();

        [BindProperty]
        public long? CustomerId { get; set; }

        public List<SupplierDto> Suppliers { get; set; } = new();
        public List<ProductDto> Products { get; set; } = new();
        public List<CustomerDto> Customers { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _orderService.GetOrderAsync(id.Value);
            if (order == null)
            {
                return NotFound();
            }

            Suppliers = await _supplierService.GetSuppliersAsync();
            Products = await _productService.GetProductsAsync();
            Customers = await _customerService.GetCustomersAsync();

            Order = new UpdateOrderDto
            {
                CustomerId = order.CustomerId,
                SupplierId = order.SupplierId,
                OrderDate = order.OrderDate,
                CustomerEmail = order.CustomerEmail,
                BillingAddress = order.BillingAddress,
                DeliveryAddress = order.DeliveryAddress,
                OrderStatus = order.OrderStatus,
                OrderItems = order.OrderItems?.Select(oi => new CreateOrderItemDto
                {
                    ProductId = oi.ProductId,
                    Quantity = oi.Quantity,
                    Price = oi.Price
                }).ToList() ?? new List<CreateOrderItemDto>()
            };

            CustomerId = order.CustomerId;

            if (Order.OrderItems.Count == 0)
            {
                Order.OrderItems.Add(new CreateOrderItemDto());
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(long? id)
        {
            // Set required fields before validation
            Order.OrderDate = DateTime.UtcNow;
            Order.CustomerId = CustomerId;

            // If CustomerId provided but CustomerEmail missing, look up the customer and set the email
            if (CustomerId.HasValue && string.IsNullOrWhiteSpace(Order.CustomerEmail))
            {
                try
                {
                    var cust = await _customerService.GetCustomerAsync(CustomerId.Value);
                    if (cust != null)
                    {
                        Order.CustomerEmail = cust.Email;
                        ModelState.Remove("Order.CustomerEmail");
                    }
                }
                catch
                {
                    // ignore
                }
            }

            // Clear ModelState errors for fields we just set
            ModelState.Remove("Order.OrderDate");
            ModelState.Remove("Order.CustomerId");

            // Additional manual checks
            if (Order.OrderItems.Any(item => item.Quantity <= 0))
            {
                ModelState.AddModelError("", "All quantities must be greater than 0.");
            }
            if (Order.OrderItems.Any(item => item.Price <= 0))
            {
                ModelState.AddModelError("", "All prices must be greater than 0.");
            }
            if (!CustomerId.HasValue && string.IsNullOrEmpty(Order.CustomerEmail))
            {
                ModelState.AddModelError("", "Either CustomerId or CustomerEmail must be provided.");
            }

            if (Order.OrderItems == null || !Order.OrderItems.Any())
            {
                ModelState.AddModelError("", "An order must have at least one item.");
            }

            if (!ModelState.IsValid)
            {
                Suppliers = await _supplierService.GetSuppliersAsync();
                Products = await _productService.GetProductsAsync();
                Customers = await _customerService.GetCustomersAsync();
                Order.OrderItems ??= new List<CreateOrderItemDto>();
                return Page();
            }

            try
            {
                await _orderService.UpdateOrderAsync(id.Value, Order);
            }
            catch (HttpRequestException ex)
            {
                ModelState.AddModelError("", $"Failed to update order: {ex.Message}");
                Suppliers = await _supplierService.GetSuppliersAsync();
                Products = await _productService.GetProductsAsync();
                Customers = await _customerService.GetCustomersAsync();
                Order.OrderItems ??= new List<CreateOrderItemDto>();
                return Page();
            }
            return RedirectToPage("./Index");
        }
    }
}