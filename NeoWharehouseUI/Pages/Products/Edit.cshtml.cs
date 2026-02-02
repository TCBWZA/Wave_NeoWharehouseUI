using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NeoWharehouseUI.Models;
using NeoWharehouseUI.Services;

namespace NeoWharehouseUI.Pages.Products
{
    public class EditModel : PageModel
    {
        private readonly ProductService _productService;

        public EditModel(ProductService productService)
        {
            _productService = productService;
        }

        [BindProperty]
        public UpdateProductDto Product { get; set; } = new();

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

            Product = new UpdateProductDto
            {
                ProductCode = product.ProductCode,
                Name = product.Name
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

            await _productService.UpdateProductAsync(id.Value, Product);
            return RedirectToPage("./Index");
        }
    }
}