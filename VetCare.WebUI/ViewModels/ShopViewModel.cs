
using VetCare.Entities.Concrete;

namespace VetCare.WebUI.ViewModels
{
    public class ShopViewModel
    {
        public List<Product> Products { get; set; } = new();

        public List<Category> Categories { get; set; } = new();

        public List<string> Brands { get; set; } = new();

        public string? Search { get; set; }

        public int? CategoryId { get; set; }

        public string? Brand { get; set; }

        public decimal? MinPrice { get; set; }

        public decimal? MaxPrice { get; set; }

        public string Sort { get; set; } = "default";
    }
}
