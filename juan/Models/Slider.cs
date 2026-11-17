using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace juan.Models
{
    public class Slider
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Alt başlıq daxil edin.")]
        public string Subtitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Əsas başlıq daxil edin.")]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string ButtonText { get; set; } = "SHOP NOW";

        public string ImageUrl { get; set; } = string.Empty;

        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}