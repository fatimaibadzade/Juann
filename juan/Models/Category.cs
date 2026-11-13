using System.ComponentModel.DataAnnotations;

namespace juan.Models
{
    public class Category : BaseEntity
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }

        public List<Product> Products { get; set; } = new();
    }
}
