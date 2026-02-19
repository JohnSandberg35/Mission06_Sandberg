using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mission06_Sandberg.Models
{
    public class Movie
    {
        [Key]
        public int MovieId { get; set; }

        // Foreign key to Categories table in the provided DB
        [Required]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        // Navigation property
        public Category? Category { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        [Range(1888, 3000, ErrorMessage = "Year must be 1888 or later.")]
        public int Year { get; set; }

        // Nullable to match the database schema (Director is not required in DB)
        public string? Director { get; set; }

        // Nullable to match the database schema (Rating is not required in DB)
        public string? Rating { get; set; }

        [Required]
        public bool Edited { get; set; }

        [Required]
        public bool CopiedToPlex { get; set; }

        public string? LentTo { get; set; }

        [MaxLength(25)]
        public string? Notes { get; set; }
    }
}