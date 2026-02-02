using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NeoWharehouseUI.Models;
using NeoWharehouseUI.Services;

namespace NeoWharehouseUI.Pages.Orders
{
    public class DeleteModel : PageModel
    {
        private readonly OrderService _orderService;

        public DeleteModel(OrderService orderService)
        {
            _orderService = orderService;
        }

        [BindProperty]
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

        public async Task<IActionResult> OnPostAsync(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                await _orderService.DeleteOrderAsync(id.Value);
            }
            catch (HttpRequestException ex)
            {
                ModelState.AddModelError("", $"Failed to delete order: {ex.Message}");
                // Reload order for display
                try
                {
                    Order = await _orderService.GetOrderAsync(id.Value);
                }
                catch
                {
                    // Ignore
                }
                return Page();
            }

            return RedirectToPage("./Index");
        }
    }
}