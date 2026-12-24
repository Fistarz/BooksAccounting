using BooksAccounting.WebApp.Models;
using BooksAccounting.WebApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BooksAccounting.Web.Pages;

public class EditModel : PageModel
{
    private readonly BookApiService _apiService;

    public EditModel(BookApiService apiService)
    {
        _apiService = apiService;
    }

    [BindProperty]
    public BookRequest Book { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public int Id { get; set; }

    public List<SelectListItem> Authors { get; set; } = new();

    public List<SelectListItem> Categories { get; set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        try
        {
            var existingBook = await _apiService.GetBookAsync(Id);

            if (existingBook == null)
                return NotFound();

            Book = new BookRequest
            {
                Title = existingBook.Title,
                Year = existingBook.Year,
                IsAvailable = existingBook.IsAvailable,
                AuthorId = existingBook.AuthorId,
                CategoryId = existingBook.CategoryId
            };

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
            await _apiService.UpdateBookAsync(Id, Book);
            return RedirectToPage("/Index");
        }
        catch (Exception)
        {
            ModelState.AddModelError(string.Empty,
                "Не удалось сохранить изменения.");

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