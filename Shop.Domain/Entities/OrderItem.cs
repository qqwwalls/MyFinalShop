using System.ComponentModel.DataAnnotations;

namespace Shop.Domain.Entities
{
    public class OrderItem
    {
        public int Id { get; set; }

        [Range(1, 1000, ErrorMessage = "Кількість має бути від 1 до 1000")]
        public int Quantity { get; set; }
    }
}