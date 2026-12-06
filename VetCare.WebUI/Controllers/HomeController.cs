using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using VetCare.Business.Abstract;
using VetCare.Entities.Concrete;
using VetCare.WebUI.Models;
using VetCare.WebUI.ViewModels;

namespace VetCare.WebUI.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductService _productService;
        private readonly IGenericService<Category> _categoryService;

        public HomeController(
            IProductService productService,
            IGenericService<Category> categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var products =
                await _productService.GetShopProductsAsync();

            var categories =
                await _categoryService.GetAllAsync(
                    x => x.IsActive);

            var model = new HomeViewModel
            {
                FeaturedProducts = products
                    .Where(x => x.IsFeatured &&
                                x.StockQuantity > 0)
                    .OrderByDescending(x => x.CreatedDate)
                    .Take(4)
                    .ToList(),

                Categories = categories
                    .OrderBy(x => x.Name)
                    .Take(6)
                    .ToList()
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ??
                            HttpContext.TraceIdentifier
            });
        }
    }
}