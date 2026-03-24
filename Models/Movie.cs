using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mission6.Models;

public class Movie
{
    // MovieId as primary key
    [Key]
    public int MovieId { get; set; }
    
    
    [Required(ErrorMessage = "Your movie must have a title!")]
    public string Title { get; set; }

    // Limit the input on Movie Year
    [Required]
    [Range(1888, 2099, ErrorMessage = "Year must be 1888 or later, Thanks!")]
    public int Year { get; set; }
    
    public string? Director { get; set; }
    
    public string? Rating { get; set; }
    
    [Required]
    public bool Edited { get; set; }

    public string? LentTo { get; set; } 
    
    
    [Required]
    public bool CopiedToPlex { get; set; }
    
    // Kept max length at 25 for good measure
    [MaxLength(25)]
    public string? Notes { get; set; }
    
    // Connect ForeignKey based on CategoryId
    [ForeignKey("CategoryId")]
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
}
