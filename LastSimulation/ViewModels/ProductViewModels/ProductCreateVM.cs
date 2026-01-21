using System.ComponentModel.DataAnnotations;

namespace LastSimulation.ViewModels.ProductViewModels
{
    public class ProductCreateVM
    {
        [Required, MinLength(3)]
        public string Name { get; set; }
        [Required, MaxLength(200)]
        public string Description { get; set; }
        [Required]
        public IFormFile Image { get; set; }
        [Required]
        public int Price { get; set; }
        [Required]
        public int CategoryId { get; set; }
    }
}
