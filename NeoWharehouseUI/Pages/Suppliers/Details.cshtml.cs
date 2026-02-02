using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NeoWharehouseUI.Models;
using NeoWharehouseUI.Services;

namespace NeoWharehouseUI.Pages.Suppliers
{
    public class DetailsModel : PageModel
    {
        private readonly SupplierService _supplierService;

        public DetailsModel(SupplierService supplierService)
        {
            _supplierService = supplierService;
        }

        public SupplierDto Supplier { get; set; } = new();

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

            Supplier = supplier;
            return Page();
        }
    }
}