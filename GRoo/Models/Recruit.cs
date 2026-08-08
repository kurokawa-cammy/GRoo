using System;
using System.ComponentModel.DataAnnotations;

namespace GRoo.Models
{
    public class Recruit
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [StringLength(200)]
        public string? Location { get; set; }

        public DateTime? EventDate { get; set; }

        public int? Capacity { get; set; }

        [EmailAddress]
        public string? ContactEmail { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
