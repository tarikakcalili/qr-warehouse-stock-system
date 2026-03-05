using System.ComponentModel.DataAnnotations;

namespace Ben.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required]
        public string? ProductName { get; set; }

        [Required]
        public string? Type { get; set; }

        [Required]
        public DateTime Date { get; set; } = DateTime.Now;
        public ICollection<Store>? Stores { get; set; }
    }
}
