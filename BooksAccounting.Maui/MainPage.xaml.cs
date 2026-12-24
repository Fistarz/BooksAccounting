using BooksAccounting.Maui.Services;

namespace BooksAccounting.Maui;

public partial class MainPage : ContentPage
{
    private readonly BookApiService _apiService;

    public MainPage()
    {
        InitializeComponent();
        _apiService = new BookApiService();
    }

    private async void OnLoadBooksClicked(object sender, EventArgs e)
    {
        try
        {
            var books = await _apiService.GetBooksAsync();
            BooksList.ItemsSource = books;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync( "Ошибка", $"Не удалось загрузить книги: {ex.Message}", "OK");
        }
    }
}