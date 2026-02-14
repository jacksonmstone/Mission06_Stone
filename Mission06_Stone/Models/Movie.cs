using System.ComponentModel.DataAnnotations;

namespace Mission06_Stone.Models;

public class Movie
{
    [Key]
    public int MovieId { get; set; }

    [Required]
    public string Category { get; set; } = string.Empty;

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Range(1888, 2100)]
    public int Year { get; set; }

    [Required]
    public string Director { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^(G|PG|PG-13|R)$")]
    public string Rating { get; set; } = string.Empty;

    public bool? Edited { get; set; }

    public string? LentTo { get; set; }

    [StringLength(25)]
    public string? Notes { get; set; }
}
