using System.ComponentModel.DataAnnotations;

namespace BooksAccounting.WebApp.Models
{
    public class BookRequest
    {
        [Required(ErrorMessage = "Введите название книги")]
        [StringLength(200, ErrorMessage = "Максимум 200 символов")]
        public string Title { get; set; } = string.Empty;

        [Range(1, 2100, ErrorMessage = "Введите корректный год")]
        public int? Year { get; set; }

        public bool IsAvailable { get; set; } = true;

        [Range(1, int.MaxValue, ErrorMessage = "Выберите автора")]
        public int AuthorId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Выберите категорию")]
        public int CategoryId { get; set; }
    }
}
