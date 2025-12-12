using System.ComponentModel.DataAnnotations;

namespace PharmacyAPI.Models
{
    public class Medicine
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }

        public ICollection<OrderItem>? OrderItems { get; set; }

        public bool RequiresPrescription { get; set; }

    }
}
