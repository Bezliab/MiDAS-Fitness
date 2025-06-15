using System.ComponentModel.DataAnnotations;

namespace MIDAS_Fitness.Models
{
    public class BlogPost
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Subtitle { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public string? ImagePath { get; set; }

        [Required]
        [StringLength(100)]
        public string Author { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? UpdatedDate { get; set; }

        public bool IsPublished { get; set; } = true;

        [StringLength(50)]
        public string Category { get; set; } = "Fitness";

        public int ViewCount { get; set; } = 0;
    }
}
