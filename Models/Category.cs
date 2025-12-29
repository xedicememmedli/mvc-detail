using Front_to_Back.Models.Base;

namespace Front_to_Back.Models
{
    public class Category : BaseEntity
    {
        public string Name { get; set; }
        public List<Product> Products { get; set; }
    }
}
