using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NeoWharehouseUI.Models;
using NeoWharehouseUI.Services;

namespace NeoWharehouseUI.Pages.Suppliers
{
    public class IndexModel : PageModel
    {
        private readonly SupplierService _supplierService;

        public IndexModel(SupplierService supplierService)
        {
            _supplierService = supplierService;
        }

        public List<SupplierDto> Suppliers { get; set; } = new();

        public async Task OnGetAsync()
        {
            try
            {
                Suppliers = await _supplierService.GetSuppliersAsync();
            }
            catch (HttpRequestException ex)
            {
                ViewData["Error"] = $"Failed to load suppliers: {ex.Message}";
            }
        }
    }
}