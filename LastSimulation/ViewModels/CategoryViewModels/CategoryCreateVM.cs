using System.ComponentModel.DataAnnotations;

namespace LastSimulation.ViewModels.CategoryViewModels
{
    public class CategoryCreateVM
    {
        [Required, MinLength(3)]
        public string Name { get; set; }
    }
}
