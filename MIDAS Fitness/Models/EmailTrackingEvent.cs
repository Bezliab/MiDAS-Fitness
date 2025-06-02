using System;
using System.ComponentModel.DataAnnotations;

namespace MIDAS_Fitness.Models
{
    public class EmailTrackingEvent
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string TrackingId { get; set; }

        [Required]
        public string RecipientEmail { get; set; }

        [Required]
        public string EmailType { get; set; }

        [Required]
        public string EventType { get; set; } // "open", "click"

        public string? LinkId { get; set; } // For click events

        public string? UserAgent { get; set; }

        public string? IpAddress { get; set; }

        [Required]
        public DateTime EventTime { get; set; }

        // Reference to related entities
        public int? UserId { get; set; }

        // Additional metadata as JSON
        public string? Metadata { get; set; }
    }

    public class EmailTrackingLink
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string TrackingId { get; set; }

        [Required]
        public string LinkId { get; set; }

        [Required]
        public string OriginalUrl { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }
    }
}