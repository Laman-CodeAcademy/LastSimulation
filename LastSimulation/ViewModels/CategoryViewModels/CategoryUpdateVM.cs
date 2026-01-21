using System.ComponentModel.DataAnnotations;

namespace LastSimulation.ViewModels.CategoryViewModels
{
    public class CategoryUpdateVM
    {
        public int Id { get; set; }

        [Required, MinLength(3)]
        public string Name { get; set; }
    }
}
