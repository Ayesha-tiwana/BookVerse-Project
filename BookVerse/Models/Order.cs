

using System.ComponentModel.DataAnnotations;

namespace BookVerse.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string UserId { get; set; } = "";

        [Required]
        public string CustomerName { get; set; } = "";

        [Required]
        public string PhoneNumber { get; set; } = "";

        [Required]
        public string DeliveryAddress { get; set; } = "";

        public decimal TotalAmount { get; set; }

        public string PaymentMethod { get; set; } = "Cash on Delivery";

        public string OrderStatus { get; set; } = "Pending";

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public ICollection<OrderItem> OrderItems { get; set; }
            = new List<OrderItem>();
    }
}
