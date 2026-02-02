using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NeoWharehouseUI.Models;
using NeoWharehouseUI.Services;

namespace NeoWharehouseUI.Pages.Products
{
    public class CreateModel : PageModel
    {
        private readonly ProductService _productService;

        public CreateModel(ProductService productService)
        {
            _productService = productService;
        }

        [BindProperty]
        public CreateProductDto Product { get; set; } = new();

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

            await _productService.CreateProductAsync(Product);
            return RedirectToPage("./Index");
        }
    }
}