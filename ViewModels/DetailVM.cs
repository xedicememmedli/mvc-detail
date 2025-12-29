using Front_to_Back.Models;

namespace Front_to_Back.ViewModels
{
    public class DetailVM
    {
         public Product Product { get; set; }
        public List<Product> RelatedProducts { get; set; }
        
    }
}