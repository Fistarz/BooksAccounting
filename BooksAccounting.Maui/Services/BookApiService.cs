using System;
using System.Net.Http.Json;
using BooksAccounting.Maui.Models;

namespace BooksAccounting.Maui.Services;

public class BookApiService
{
    private readonly HttpClient _httpClient;

    public BookApiService()
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://127.0.0.1:5047/")
        };
    }

    public async Task<List<Book>> GetBooksAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Book>>("api/books") ?? new List<Book>();
    }

    public async Task<List<Author>> GetAuthorsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Author>>("api/authors") ?? new List<Author>();
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Category>>("api/categories") ?? new List<Category>();
    }
}