using BooksAccounting.WebApp.Models;
using BooksAccounting.WebApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BooksAccounting.Web.Pages;

public class AddModel : PageModel
{
    private readonly BookApiService _apiService;

    public AddModel(BookApiService apiService)
    {
        _apiService = apiService;
    }

    [BindProperty]
    public BookRequest Book { get; set; } = new();

    public List<SelectListItem> Authors { get; set; } = new();

    public List<SelectListItem> Categories { get; set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        try
        {
            await LoadListsAsync();
            return Page();
        }
        catch (Exception)
        {
            return RedirectToPage("/Index");
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadListsAsync();
            return Page();
        }

        try
        {
            await _apiService.CreateBookAsync(Book);
            return RedirectToPage("/Index");
        }
        catch (Exception)
        {
            ModelState.AddModelError(string.Empty,"Не удалось добавить книгу. Проверьте Web API.");

            await LoadListsAsync();
            return Page();
        }
    }

    private async Task LoadListsAsync()
    {
        var authors = await _apiService.GetAuthorsAsync();
        var categories = await _apiService.GetCategoriesAsync();

        Authors = authors.Select(a => new SelectListItem
        {
            Value = a.Id.ToString(),
            Text = a.Name
        }).ToList();

        Categories = categories.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = c.Name
        }).ToList();
    }
}