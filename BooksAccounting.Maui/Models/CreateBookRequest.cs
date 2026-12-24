using System;
namespace BooksAccounting.Maui.Models;

public class CreateBookRequest
{
    public string Title { get; set; } = string.Empty;
    public int? Year { get; set; }
    public bool IsAvailable { get; set; } = true;
    public int AuthorId { get; set; }
    public int CategoryId { get; set; }
}