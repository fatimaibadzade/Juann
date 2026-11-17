using System.Collections.Generic;

namespace juan.Models
{
    public class HomeViewModel
    {
        public List<Product> Products { get; set; } = [];
        public List<Slider> Sliders { get; set; } = [];
    }
}