using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NeoWharehouseUI.Models;
using NeoWharehouseUI.Services;

namespace NeoWharehouseUI.Pages.Orders
{
    public class CreateModel : PageModel
    {
        private readonly OrderService _orderService;
        private readonly SupplierService _supplierService;
        private readonly ProductService _productService;
        private readonly CustomerService _customerService;

        public CreateModel(OrderService orderService, SupplierService supplierService, ProductService productService, CustomerService customerService)
        {
            _orderService = orderService;
            _supplierService = supplierService;
            _productService = productService;
            _customerService = customerService;
        }

        [BindProperty]
        public CreateOrderDto Order { get; set; } = new();

        [BindProperty]
        public long? CustomerId { get; set; }

        public List<SupplierDto> Suppliers { get; set; } = new();
        public List<ProductDto> Products { get; set; } = new();
        public List<CustomerDto> Customers { get; set; } = new();
        
        public async Task<IActionResult> OnGetAsync()
        {
            Suppliers = await _supplierService.GetSuppliersAsync();
            Products = await _productService.GetProductsAsync();
            Customers = await _customerService.GetCustomersAsync();
            Order.OrderItems = new List<CreateOrderItemDto>();
            // ensure nested address object exists so razor binding to nested properties works
            Order.BillingAddress ??= new AddressDto();
            // DeliveryAddress may remain null until user provides values
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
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
                    // ignore lookup errors here; validation will catch missing customer/email if needed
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
                await _orderService.CreateOrderAsync(Order);
            }
            catch (HttpRequestException ex)
            {
                ModelState.AddModelError("", $"Failed to create order: {ex.Message}");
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