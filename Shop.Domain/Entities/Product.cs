using System.ComponentModel.DataAnnotations;

namespace Shop.Domain.Entities
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ім'я продукту є обов'язковим")]
        [MaxLength(1000, ErrorMessage = "Ім'я не може бути довшим за 1000 символів")]
        public string Name { get; set; }

        [Range(0.01, (double)decimal.MaxValue, ErrorMessage = "Ціна має бути більшою за 0")]
        public decimal Price { get; set; }

        // Зв'язок Many-to-Many
        public List<CategoryProduct> CategoryProducts { get; set; } = new();
    }
}