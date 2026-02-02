using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NeoWharehouseUI.Models;
using NeoWharehouseUI.Services;

namespace NeoWharehouseUI.Pages.Suppliers
{
    public class EditModel : PageModel
    {
        private readonly SupplierService _supplierService;

        public EditModel(SupplierService supplierService)
        {
            _supplierService = supplierService;
        }

        [BindProperty]
        public UpdateSupplierDto Supplier { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var supplier = await _supplierService.GetSupplierAsync(id.Value);
            if (supplier == null)
            {
                return NotFound();
            }

            Supplier = new UpdateSupplierDto
            {
                Name = supplier.Name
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

            await _supplierService.UpdateSupplierAsync(id.Value, Supplier);
            return RedirectToPage("./Index");
        }
    }
}