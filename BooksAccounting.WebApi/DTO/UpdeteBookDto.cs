using System.ComponentModel.DataAnnotations;

namespace BookCatalog.WebApi.DTO;

public class UpdateBookDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public int? Year { get; set; }

    public bool IsAvailable { get; set; }

    [Range(1, int.MaxValue)]
    public int AuthorId { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }
}