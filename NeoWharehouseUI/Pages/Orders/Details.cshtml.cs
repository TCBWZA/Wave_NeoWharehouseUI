using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NeoWharehouseUI.Models;
using NeoWharehouseUI.Services;

namespace NeoWharehouseUI.Pages.Orders
{
    public class DetailsModel : PageModel
    {
        private readonly OrderService _orderService;

        public DetailsModel(OrderService orderService)
        {
            _orderService = orderService;
        }

        public OrderDto Order { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                Order = await _orderService.GetOrderAsync(id.Value);
            }
            catch (HttpRequestException ex)
            {
                ViewData["Error"] = $"Failed to load order: {ex.Message}";
                return Page();
            }

            if (Order == null)
            {
                return NotFound();
            }

            return Page();
        }
    }
}