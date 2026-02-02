using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NeoWharehouseUI.Models;
using NeoWharehouseUI.Services;

namespace NeoWharehouseUI.Pages.Customers
{
    public class DeleteModel : PageModel
    {
        private readonly CustomerService _customerService;

        public DeleteModel(CustomerService customerService)
        {
            _customerService = customerService;
        }

        [BindProperty]
        public CustomerDto Customer { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _customerService.GetCustomerAsync(id.Value);
            if (customer == null)
            {
                return NotFound();
            }

            Customer = customer;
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
                await _customerService.DeleteCustomerAsync(id.Value);
            }
            catch (HttpRequestException ex)
            {
                ModelState.AddModelError("", $"Failed to delete customer: {ex.Message}");
                // Reload customer
                try
                {
                    Customer = await _customerService.GetCustomerAsync(id.Value);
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