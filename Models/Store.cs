using System.ComponentModel.DataAnnotations;

namespace Ben.Models
{
    public class Store
    {
        [Key]
        public int StoreId { get; set; }

        [Required]
        public int ProductId { get; set; }
        public Product Product { get; set; }

        [Required]
        public DateTime ToStoreRegister { get; set; } = DateTime.Now;

        public DateTime? FromStoreExit { get; set; } = DateTime.Now;

        [Required]
        public int SectionId { get; set; }
        public Section section { get; set; }
    }
}
