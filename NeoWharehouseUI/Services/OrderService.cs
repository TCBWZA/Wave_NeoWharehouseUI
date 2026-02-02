using NeoWharehouseUI.Models;
using System.Net.Http.Json;

namespace NeoWharehouseUI.Services
{
    public class OrderService
    {
        private readonly HttpClient _httpClient;

        public OrderService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("ApiClient");
        }

        public async Task<List<OrderDto>> GetOrdersAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<OrderDto>>("api/Orders") ?? new List<OrderDto>();
        }

        public async Task<OrderDto?> GetOrderAsync(long id)
        {
            return await _httpClient.GetFromJsonAsync<OrderDto>($"api/Orders/{id}");
        }

        public async Task<OrderDto?> CreateOrderAsync(CreateOrderDto order)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Orders", order);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<OrderDto>();
        }

        public async Task<OrderDto?> UpdateOrderAsync(long id, UpdateOrderDto order)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Orders/{id}", order);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<OrderDto>();
        }

        public async Task DeleteOrderAsync(long id)
        {
            var response = await _httpClient.DeleteAsync($"api/Orders/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}