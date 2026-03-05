using System.ComponentModel.DataAnnotations;

namespace Ben.Models
{
    public class Section
    {
        [Key]
        public int SectionId { get; set; }

        [Required]
        public string SectionName { get; set; }
        public ICollection<Store>? Stores { get; set; }
    }
}
