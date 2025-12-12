using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmacyAPI.Models
{
    public class Prescription
    {
        public int Id { get; set; }

        [Required]
        public string FilePath { get; set; } = string.Empty;

        public string? OriginalFileName { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.Now;

        [Required]
        public string Status { get; set; } = "Pending";

        [ForeignKey("User")]
        public int UserId { get; set; }
        public User? User { get; set; }

        public string? VerifiedBy { get; set; }

        public Order? Order { get; set; }
    }
}
