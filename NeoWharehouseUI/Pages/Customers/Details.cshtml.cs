using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NeoWharehouseUI.Models;
using NeoWharehouseUI.Services;

namespace NeoWharehouseUI.Pages.Customers
{
    public class DetailsModel : PageModel
    {
        private readonly CustomerService _customerService;
        private readonly TelephoneNumberService _telephoneNumberService;

        public DetailsModel(CustomerService customerService, TelephoneNumberService telephoneNumberService)
        {
            _customerService = customerService;
            _telephoneNumberService = telephoneNumberService;
        }

        public CustomerDto Customer { get; set; } = new();

        [BindProperty]
        public CreateTelephoneNumberDto NewPhone { get; set; } = new();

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
            NewPhone.CustomerId = id.Value;
            return Page();
        }

        public async Task<IActionResult> OnPostAddPhoneAsync(long id)
        {
            if (!ModelState.IsValid)
            {
                Customer = await _customerService.GetCustomerAsync(id);
                return Page();
            }

            await _telephoneNumberService.CreateTelephoneNumberAsync(NewPhone);
            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostDeletePhoneAsync(long id, long phoneId)
        {
            await _telephoneNumberService.DeleteTelephoneNumberAsync(phoneId);
            return RedirectToPage(new { id });
        }

        public async Task<IActionResult> OnPostUpdatePhoneAsync(long id, long phoneId, string type, string number)
        {
            var updateDto = new UpdateTelephoneNumberDto { Type = type, Number = number };
            await _telephoneNumberService.UpdateTelephoneNumberAsync(phoneId, updateDto);
            return RedirectToPage(new { id });
        }
    }
}