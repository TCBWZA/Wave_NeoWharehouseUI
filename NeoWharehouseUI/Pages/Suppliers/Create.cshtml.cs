using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NeoWharehouseUI.Models;
using NeoWharehouseUI.Services;

namespace NeoWharehouseUI.Pages.Suppliers
{
    public class CreateModel : PageModel
    {
        private readonly SupplierService _supplierService;

        public CreateModel(SupplierService supplierService)
        {
            _supplierService = supplierService;
        }

        [BindProperty]
        public CreateSupplierDto Supplier { get; set; } = new();

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            await _supplierService.CreateSupplierAsync(Supplier);
            return RedirectToPage("./Index");
        }
    }
}