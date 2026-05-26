using Simulation1.Models.Base;

namespace Simulation1.Models
{
    public class Category:BaseEntity
    {
        public string Name { get; set; }
        public List<Product>Products{ get; set; }
    }
}
