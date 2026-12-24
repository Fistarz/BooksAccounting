using System.ComponentModel.DataAnnotations;

namespace BooksAccounting.WebApi.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        public int? Year { get; set; }
        public bool IsAvailable { get; set; }
        public int AuthorId { get; set; }
        public int CategoryId { get; set; }

        public Author Author { get; set; } = null!;

        public Category Category { get; set; } = null!;
    }
}
