using System.ComponentModel.DataAnnotations;

namespace juan.Areas.Admin.ViewModels.Product
{
    public class UpdateProductVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        [Required]
        public int? CategoryId { get; set; }

        public decimal Price { get; set; }
        public string Description { get; set; }
        public IFormFile? Photo { get; set; }


    }
}
