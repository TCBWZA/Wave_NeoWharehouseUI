using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NeoWharehouseUI.Models;
using NeoWharehouseUI.Services;

namespace NeoWharehouseUI.Pages.Products
{
    public class IndexModel : PageModel
    {
        private readonly ProductService _productService;

        public IndexModel(ProductService productService)
        {
            _productService = productService;
        }

        public List<ProductDto> Products { get; set; } = new();

        public async Task OnGetAsync()
        {
            try
            {
                Products = await _productService.GetProductsAsync();
            }
            catch (HttpRequestException ex)
            {
                ViewData["Error"] = $"Failed to load products: {ex.Message}";
            }
        }
    }
}