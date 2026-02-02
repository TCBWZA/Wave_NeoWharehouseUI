using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NeoWharehouseUI.Models;
using NeoWharehouseUI.Services;

namespace NeoWharehouseUI.Pages.Orders
{
    public class IndexModel : PageModel
    {
        private readonly OrderService _orderService;

        public IndexModel(OrderService orderService)
        {
            _orderService = orderService;
        }

        public List<OrderDto> Orders { get; set; } = new();

        public async Task OnGetAsync()
        {
            try
            {
                Orders = await _orderService.GetOrdersAsync();
            }
            catch (HttpRequestException ex)
            {
                ViewData["Error"] = $"Failed to load orders: {ex.Message}";
            }
        }
    }
}