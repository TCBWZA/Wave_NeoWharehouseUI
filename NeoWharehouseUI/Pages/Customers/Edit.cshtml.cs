using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NeoWharehouseUI.Models;
using NeoWharehouseUI.Services;

namespace NeoWharehouseUI.Pages.Customers
{
    public class EditModel : PageModel
    {
        private readonly CustomerService _customerService;

        public EditModel(CustomerService customerService)
        {
            _customerService = customerService;
        }

        [BindProperty]
        public UpdateCustomerDto Customer { get; set; } = new();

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

            Customer = new UpdateCustomerDto
            {
                Name = customer.Name,
                Email = customer.Email
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(long? id)
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (id == null)
            {
                return NotFound();
            }

            try
            {
                await _customerService.UpdateCustomerAsync(id.Value, Customer);
            }
            catch (HttpRequestException ex)
            {
                ModelState.AddModelError("", $"Failed to update customer: {ex.Message}");
                return Page();
            }

            return RedirectToPage("./Index");
        }
    }
}