
using System.ComponentModel.DataAnnotations;

namespace BookVerse.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = "";

        [Required]
        public string Author { get; set; } = "";

        [Range(0.01, 1000000)]
        public decimal Price { get; set; }

        public string Description { get; set; } = "";

        public string ImageUrl { get; set; } = "";

        [Range(0, 100000)]
        [Display(Name = "Available Stock")]
        public int StockQuantity { get; set; } = 10;

        public int CategoryId { get; set; }

        public Category? Category { get; set; }
    }
}
