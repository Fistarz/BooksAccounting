using BooksAccounting.WebApp.Models;
using System.Net.Http.Json;

namespace BooksAccounting.WebApp.Services;

public class BookApiService
{
    private readonly HttpClient _httpClient;

    public BookApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Book>> GetBooksAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Book>>("api/books")
               ?? new List<Book>();
    }

    public async Task<Book?> GetBookAsync(int id)
    {
        var response = await _httpClient.GetAsync($"api/books/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<Book>();
    }

    public async Task<List<Author>> GetAuthorsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Author>>("api/authors")
               ?? new List<Author>();
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Category>>("api/categories")
               ?? new List<Category>();
    }

    public async Task CreateBookAsync(BookRequest book)
    {
        var response = await _httpClient.PostAsJsonAsync("api/books", book);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateBookAsync(int id, BookRequest book)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/books/{id}", book);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteBookAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/books/{id}");
        response.EnsureSuccessStatusCode();
    }
}