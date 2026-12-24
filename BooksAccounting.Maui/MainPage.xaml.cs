using BooksAccounting.Maui.Models;
using BooksAccounting.Maui.Services;

namespace BooksAccounting.Maui;

public partial class MainPage : ContentPage
{
    private readonly BookApiService _apiService;

    public MainPage()
    {
        InitializeComponent();
        _apiService = new BookApiService();

        LoadAuthorsAndCategoriesAsync();
    }

    private async void LoadAuthorsAndCategoriesAsync()
    {
        try
        {
            AuthorPicker.ItemsSource = await _apiService.GetAuthorsAsync();
            CategoryPicker.ItemsSource = await _apiService.GetCategoriesAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ошибка", ex.Message, "OK");
        }
    }

    private async void OnLoadBooksClicked(object sender, EventArgs e)
    {
        await LoadBooksAsync();
    }

    private async Task LoadBooksAsync()
    {
        try
        {
            var books = await _apiService.GetBooksAsync();
            BooksList.ItemsSource = books;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ошибка", ex.Message, "OK");
        }
    }

    private async void OnAddBookClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleEntry.Text))
        {
            await DisplayAlertAsync("Ошибка", "Введите название книги.", "OK");
            return;
        }

        if (!int.TryParse(YearEntry.Text, out int year))
        {
            await DisplayAlertAsync("Ошибка", "Введите корректный год издания.", "OK");
            return;
        }

        if (AuthorPicker.SelectedItem is not Author author ||
            CategoryPicker.SelectedItem is not Category category)
        {
            await DisplayAlertAsync("Ошибка", "Выберите автора и категорию.", "OK");
            return;
        }

        try
        {
            var newBook = new CreateBookRequest
            {
                Title = TitleEntry.Text.Trim(),
                Year = year,
                IsAvailable = AvailableSwitch.IsToggled,
                AuthorId = author.Id,
                CategoryId = category.Id
            };
            bool isEditing = _editingBookId.HasValue;

            if (_editingBookId.HasValue)
            {
                var updateBook = new UpdateBookRequest
                {
                    Title = newBook.Title,
                    Year = newBook.Year,
                    IsAvailable = newBook.IsAvailable,
                    AuthorId = newBook.AuthorId,
                    CategoryId = newBook.CategoryId
                };

                await _apiService.UpdateBookAsync(_editingBookId.Value, updateBook);
            }
            else
            {
                await _apiService.CreateBookAsync(newBook);
            }

            _editingBookId = null;
            AddBookButton.Text = "Добавить книгу";

            if (_editingBookId.HasValue)
            {
                await DisplayAlertAsync("Успех", "Книга обновлена.", "OK");
            }
            else
            {
                await DisplayAlertAsync("Успех", "Книга добавлена.", "OK");
            }

            TitleEntry.Text = string.Empty;
            YearEntry.Text = string.Empty;
            AuthorPicker.SelectedItem = null;
            CategoryPicker.SelectedItem = null;
            AvailableSwitch.IsToggled = true;

            await LoadBooksAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ошибка", ex.Message, "OK");
        }
    }

    private int? _editingBookId;

    private void OnEditBookClicked(object sender, EventArgs e)
    {
        if (sender is not Button button ||
            button.BindingContext is not Book book)
        {
            return;
        }

        _editingBookId = book.Id;

        TitleEntry.Text = book.Title;
        YearEntry.Text = book.Year?.ToString();
        AvailableSwitch.IsToggled = book.IsAvailable;

        if (AuthorPicker.ItemsSource is List<Author> authors)
        {
            AuthorPicker.SelectedItem =
                authors.FirstOrDefault(a => a.Id == book.AuthorId);
        }

        if (CategoryPicker.ItemsSource is List<Category> categories)
        {
            CategoryPicker.SelectedItem =
                categories.FirstOrDefault(c => c.Id == book.CategoryId);
        }

        AddBookButton.Text = "Сохранить изменения";
    }
    private async void OnDeleteBookClicked(object sender, EventArgs e)
    {
        if (sender is not Button button ||
            button.CommandParameter is not Book book)
        {
            return;
        }

        bool confirm = await DisplayAlertAsync( "Подтверждение", $"Удалить книгу «{book.Title}»?", "Удалить", "Отмена");

        if (!confirm)
            return;

        try
        {
            await _apiService.DeleteBookAsync(book.Id);

            await LoadBooksAsync();

            await DisplayAlertAsync( "Успех", "Книга удалена.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ошибка", ex.Message, "OK");
        }
    }
}