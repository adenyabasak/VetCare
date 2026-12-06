using VetCare.Entities.Concrete;

namespace VetCare.WebUI.ViewModels
{
    public class HomeViewModel
    {
        public List<Product> FeaturedProducts { get; set; }
            = new List<Product>();

        public List<Category> Categories { get; set; }
            = new List<Category>();
    }
}