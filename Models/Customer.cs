using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ECommerceApi.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? Address { get; set; }

        // Navigation property for orders
        [JsonIgnore]
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}    
