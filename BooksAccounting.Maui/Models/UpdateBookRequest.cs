using System;
using System.Collections.Generic;
using System.Text;

namespace BooksAccounting.Maui.Models;

public class UpdateBookRequest
{
    public string Title { get; set; } = string.Empty;
    public int? Year { get; set; }
    public bool IsAvailable { get; set; }
    public int AuthorId { get; set; }
    public int CategoryId { get; set; }
}