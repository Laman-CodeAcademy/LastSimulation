using LastSimulation.Models.common;

namespace LastSimulation.Models
{
    public class Category:BaseEntity
    {
        public string Name { get; set; }
        public ICollection<Product> Products { get; set; } = [];
    }
}
