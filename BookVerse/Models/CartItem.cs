
namespace BookVerse.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        public int BookId { get; set; }

        public string Title { get; set; } = "";

        public int Quantity { get; set; } = 1;

        // Identifies the customer who owns this cart item
        public string UserId { get; set; } = "";

        public Book? Book { get; set; }
    }
}
