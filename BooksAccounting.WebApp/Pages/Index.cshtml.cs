using BooksAccounting.WebApp.Models;
using BooksAccounting.WebApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BooksAccounting.Web.Pages;

public class IndexModel : PageModel
{
    private readonly BookApiService _apiService;

    public IndexModel(BookApiService apiService)
    {
        _apiService = apiService;
    }

    public List<Book> Books { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync()
    {
        try
        {
            Books = await _apiService.GetBooksAsync();
        }
        catch (Exception)
        {
            ErrorMessage = "Не удалось загрузить книги. Проверьте, запущен ли Web API.";
        }
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        try
        {
            await _apiService.DeleteBookAsync(id);
            return RedirectToPage();
        }
        catch (Exception)
        {
            ErrorMessage = "Не удалось удалить книгу.";
            await LoadBooksAsync();
            return Page();
        }
    }

    private async Task LoadBooksAsync()
    {
        try
        {
            Books = await _apiService.GetBooksAsync();
        }
        catch (Exception)
        {
            Books = new List<Book>();
        }
    }
}