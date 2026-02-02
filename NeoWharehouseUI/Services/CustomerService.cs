using NeoWharehouseUI.Models;
using System.Net.Http.Json;

namespace NeoWharehouseUI.Services
{
    public class CustomerService
    {
        private readonly HttpClient _httpClient;

        public CustomerService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("ApiClient");
        }

        public async Task<List<CustomerDto>> GetCustomersAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<CustomerDto>>("api/Customers") ?? new List<CustomerDto>();
        }

        public async Task<CustomerDto?> GetCustomerAsync(long id)
        {
            return await _httpClient.GetFromJsonAsync<CustomerDto>($"api/Customers/{id}");
        }

        public async Task<CustomerDto?> CreateCustomerAsync(CreateCustomerDto customer)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Customers", customer);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<CustomerDto>();
        }

        public async Task<CustomerDto?> UpdateCustomerAsync(long id, UpdateCustomerDto customer)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Customers/{id}", customer);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<CustomerDto>();
        }

        public async Task DeleteCustomerAsync(long id)
        {
            var response = await _httpClient.DeleteAsync($"api/Customers/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}