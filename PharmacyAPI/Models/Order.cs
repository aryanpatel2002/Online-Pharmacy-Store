using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PharmacyAPI.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }
        public User? User { get; set; }     

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = "Pending";

        public int? PrescriptionId { get; set; }
        public Prescription? Prescription { get; set; }     

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}
