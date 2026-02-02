using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NeoWharehouseUI.Models;
using NeoWharehouseUI.Services;

namespace NeoWharehouseUI.Pages.Customers
{
    public class IndexModel : PageModel
    {
        private readonly CustomerService _customerService;

        public IndexModel(CustomerService customerService)
        {
            _customerService = customerService;
        }

        public List<CustomerDto> Customers { get; set; } = new();

        public async Task OnGetAsync()
        {
            try
            {
                Customers = await _customerService.GetCustomersAsync();
            }
            catch (HttpRequestException ex)
            {
                ViewData["Error"] = $"Failed to load customers: {ex.Message}";
            }
        }
    }
}