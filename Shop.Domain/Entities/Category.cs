using System.ComponentModel.DataAnnotations;

namespace Shop.Domain.Entities
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва категорії є обов'язковою")]
        [MaxLength(1000)]
        public string Name { get; set; }

        // Зв'язок Many-to-Many
        public List<CategoryProduct> CategoryProducts { get; set; } = new();
    }
}