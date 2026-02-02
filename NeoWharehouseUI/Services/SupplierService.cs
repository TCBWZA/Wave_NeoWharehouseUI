using NeoWharehouseUI.Models;
using System.Net.Http.Json;

namespace NeoWharehouseUI.Services
{
    public class SupplierService
    {
        private readonly HttpClient _httpClient;

        public SupplierService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("ApiClient");
        }

        public async Task<List<SupplierDto>> GetSuppliersAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<SupplierDto>>("api/Suppliers") ?? new List<SupplierDto>();
        }

        public async Task<SupplierDto?> GetSupplierAsync(long id)
        {
            return await _httpClient.GetFromJsonAsync<SupplierDto>($"api/Suppliers/{id}");
        }

        public async Task<SupplierDto?> CreateSupplierAsync(CreateSupplierDto supplier)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Suppliers", supplier);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<SupplierDto>();
        }

        public async Task<SupplierDto?> UpdateSupplierAsync(long id, UpdateSupplierDto supplier)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Suppliers/{id}", supplier);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<SupplierDto>();
        }

        public async Task DeleteSupplierAsync(long id)
        {
            var response = await _httpClient.DeleteAsync($"api/Suppliers/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}