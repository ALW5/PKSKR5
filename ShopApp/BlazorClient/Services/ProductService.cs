using System.Net.Http.Json;
using BlazorClient.Models;

namespace BlazorClient.Services;

public class ProductService
{
    private readonly HttpClient _http;
    private const string BaseUrl = "api/products";

    public ProductService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _http.GetFromJsonAsync<List<Product>>(BaseUrl) ?? new();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _http.GetFromJsonAsync<Product>($"{BaseUrl}/{id}");
    }

    public async Task<Product?> CreateAsync(Product product)
    {
        var response = await _http.PostAsJsonAsync(BaseUrl, product);
        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<Product>();
        return null;
    }

    public async Task<Product?> UpdateAsync(Product product)
    {
        var response = await _http.PutAsJsonAsync($"{BaseUrl}/{product.Id}", product);
        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<Product>();
        return null;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _http.DeleteAsync($"{BaseUrl}/{id}");
        return response.IsSuccessStatusCode;
    }
}
