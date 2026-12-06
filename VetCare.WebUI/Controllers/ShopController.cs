
using Microsoft.AspNetCore.Mvc;
using VetCare.Business.Abstract;
using VetCare.Entities.Concrete;
using VetCare.WebUI.ViewModels;

namespace VetCare.WebUI.Controllers
{
    public class ShopController : Controller
    {
        private readonly IProductService _productService;
        private readonly IGenericService<Category> _categoryService;

        public ShopController(
            IProductService productService,
            IGenericService<Category> categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            string? search,
            int? categoryId,
            string? brand,
            decimal? minPrice,
            decimal? maxPrice,
            string sort = "default")
        {
            if (minPrice < 0 || maxPrice < 0)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Fiyat negatif olamaz.");
            }

            if (minPrice.HasValue &&
                maxPrice.HasValue &&
                minPrice.Value > maxPrice.Value)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Minimum fiyat maksimum fiyattan büyük olamaz.");
            }

            var categories =
                await _categoryService.GetAllAsync(
                    x => x.IsActive);

            var allProducts =
                await _productService.GetShopProductsAsync();

            var products = ModelState.IsValid
                ? await _productService.GetShopProductsAsync(
                    search,
                    categoryId,
                    brand,
                    minPrice,
                    maxPrice)
                : new List<Product>();

            products = sort switch
            {
                "price-asc" => products
                    .OrderBy(x => x.Price).ToList(),

                "price-desc" => products
                    .OrderByDescending(x => x.Price).ToList(),

                "name-asc" => products
                    .OrderBy(x => x.Name).ToList(),

                "newest" => products
                    .OrderByDescending(x => x.CreatedDate).ToList(),

                _ => products
                    .OrderByDescending(x => x.IsFeatured)
                    .ThenByDescending(x => x.CreatedDate)
                    .ToList()
            };

            var model = new ShopViewModel
            {
                Products = products,

                Categories = categories
                    .OrderBy(x => x.Name)
                    .ToList(),

                Brands = allProducts
                    .Where(x => !string.IsNullOrWhiteSpace(x.Brand))
                    .Select(x => x.Brand!)
                    .Distinct()
                    .OrderBy(x => x)
                    .ToList(),

                Search = search,
                CategoryId = categoryId,
                Brand = brand,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                Sort = sort
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var products = await _productService.GetAllAsync(
                x => x.Id == id &&
                     x.IsActive &&
                     x.Category.IsActive,
                x => x.Category);

            var product = products.FirstOrDefault();

            if (product == null)
                return NotFound();

            return View(product);
        }
    }
}
