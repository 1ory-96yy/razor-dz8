using System.ComponentModel.DataAnnotations;

namespace WebApplication8.Models
{
    public class Product
    {
        [Required]
        public string Name { get; set; }

        [Required]
        [Range(1, 10000)]
        public decimal Price { get; set; }

        [StringLength(100)]
        public string Description { get; set; }
    }
}