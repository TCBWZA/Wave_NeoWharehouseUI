using NeoWharehouseUI.Models;
using System.Net.Http.Json;

namespace NeoWharehouseUI.Services
{
    public class ProductService
    {
        private readonly HttpClient _httpClient;

        public ProductService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("ApiClient");
        }

        public async Task<List<ProductDto>> GetProductsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<ProductDto>>("api/Products") ?? new List<ProductDto>();
        }

        public async Task<ProductDto?> GetProductAsync(long id)
        {
            return await _httpClient.GetFromJsonAsync<ProductDto>($"api/Products/{id}");
        }

        public async Task<ProductDto?> CreateProductAsync(CreateProductDto product)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Products", product);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ProductDto>();
        }

        public async Task<ProductDto?> UpdateProductAsync(long id, UpdateProductDto product)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Products/{id}", product);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ProductDto>();
        }

        public async Task DeleteProductAsync(long id)
        {
            var response = await _httpClient.DeleteAsync($"api/Products/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}