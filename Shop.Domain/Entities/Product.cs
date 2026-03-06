using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Shop.Domain.Entities
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Range(0.01, 1000000)]
        public decimal Price { get; set; }

        [Required]
        public int Store { get; set; } 
        public List<CategoryProduct> CategoryProducts { get; set; } = new();
    }
}