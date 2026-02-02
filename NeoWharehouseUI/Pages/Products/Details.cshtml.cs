using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NeoWharehouseUI.Models;
using NeoWharehouseUI.Services;

namespace NeoWharehouseUI.Pages.Products
{
    public class DetailsModel : PageModel
    {
        private readonly ProductService _productService;

        public DetailsModel(ProductService productService)
        {
            _productService = productService;
        }

        public ProductDto Product { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _productService.GetProductAsync(id.Value);
            if (product == null)
            {
                return NotFound();
            }

            Product = product;
            return Page();
        }
    }
}