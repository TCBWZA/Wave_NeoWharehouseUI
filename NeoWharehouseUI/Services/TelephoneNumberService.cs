using NeoWharehouseUI.Models;
using System.Net.Http.Json;

namespace NeoWharehouseUI.Services
{
    public class TelephoneNumberService
    {
        private readonly HttpClient _httpClient;

        public TelephoneNumberService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("ApiClient");
        }

        public async Task<List<TelephoneNumberDto>> GetTelephoneNumbersAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<TelephoneNumberDto>>("api/TelephoneNumbers") ?? new List<TelephoneNumberDto>();
        }

        public async Task<TelephoneNumberDto?> GetTelephoneNumberAsync(long id)
        {
            return await _httpClient.GetFromJsonAsync<TelephoneNumberDto>($"api/TelephoneNumbers/{id}");
        }

        public async Task<TelephoneNumberDto?> CreateTelephoneNumberAsync(CreateTelephoneNumberDto telephoneNumber)
        {
            var response = await _httpClient.PostAsJsonAsync("api/TelephoneNumbers", telephoneNumber);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<TelephoneNumberDto>();
        }

        public async Task<TelephoneNumberDto?> UpdateTelephoneNumberAsync(long id, UpdateTelephoneNumberDto telephoneNumber)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/TelephoneNumbers/{id}", telephoneNumber);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<TelephoneNumberDto>();
        }

        public async Task DeleteTelephoneNumberAsync(long id)
        {
            var response = await _httpClient.DeleteAsync($"api/TelephoneNumbers/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}