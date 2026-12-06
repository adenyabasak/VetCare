
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetCare.Business.Abstract;
using VetCare.Entities.Concrete;
using VetCare.WebUI.ViewModels;

namespace VetCare.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductsController : Controller
    {
        private readonly IGenericService<Product> _productService;
        private readonly IGenericService<Category> _categoryService;
        private readonly IWebHostEnvironment _environment;

        public ProductsController(
            IGenericService<Product> productService,
            IGenericService<Category> categoryService,
            IWebHostEnvironment environment)
        {
            _productService = productService;
            _categoryService = categoryService;
            _environment = environment;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            string? search, int? categoryId)
        {
            var products = await _productService.GetAllAsync();
            var categories = await _categoryService.GetAllAsync();

            var query = products.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x =>
                    x.Name.Contains(search,
                        StringComparison.OrdinalIgnoreCase) ||
                    (x.Brand != null &&
                     x.Brand.Contains(search,
                        StringComparison.OrdinalIgnoreCase)));
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(x =>
                    x.CategoryId == categoryId.Value);
            }

            ViewBag.Categories = new SelectList(
                categories, "Id", "Name", categoryId);

            ViewBag.CategoryNames = categories.ToDictionary(
                x => x.Id, x => x.Name);

            ViewBag.Search = search;

            return View(query.OrderByDescending(x => x.Id).ToList());
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new ProductViewModel();

            await LoadCategoriesAsync(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            ProductViewModel model)
        {
            await ValidateProductAsync(model);

            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync(model);
                return View(model);
            }

            var product = new Product
            {
                Name = model.Name.Trim(),
                Description = model.Description,
                Brand = model.Brand,
                SKU = NormalizeSku(model.SKU),
                Price = model.Price,
                StockQuantity = model.StockQuantity,
                CriticalStockLevel = model.CriticalStockLevel,
                CategoryId = model.CategoryId,
                IsFeatured = model.IsFeatured,
                IsActive = model.IsActive
            };

            if (model.ImageFile != null)
            {
                product.ImageUrl =
                    await SaveImageAsync(model.ImageFile);
            }

            try
            {
                await _productService.AddAsync(product);
            }
            catch (DbUpdateException)
            {
                DeleteImage(product.ImageUrl);

                ModelState.AddModelError(string.Empty,
                    "Ürün kaydedilemedi.");

                await LoadCategoriesAsync(model);
                return View(model);
            }

            TempData["Success"] = "Ürün başarıyla eklendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productService.GetByIdAsync(id);

            if (product == null)
                return NotFound();

            var model = new ProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Brand = product.Brand,
                SKU = product.SKU,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                CriticalStockLevel = product.CriticalStockLevel,
                CategoryId = product.CategoryId,
                ImageUrl = product.ImageUrl,
                IsFeatured = product.IsFeatured,
                IsActive = product.IsActive
            };

            await LoadCategoriesAsync(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, ProductViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            var product = await _productService.GetByIdAsync(id);

            if (product == null)
                return NotFound();

            model.ImageUrl = product.ImageUrl;

            await ValidateProductAsync(model);

            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync(model);
                return View(model);
            }

            product.Name = model.Name.Trim();
            product.Description = model.Description;
            product.Brand = model.Brand;
            product.SKU = NormalizeSku(model.SKU);
            product.Price = model.Price;
            product.StockQuantity = model.StockQuantity;
            product.CriticalStockLevel = model.CriticalStockLevel;
            product.CategoryId = model.CategoryId;
            product.IsFeatured = model.IsFeatured;
            product.IsActive = model.IsActive;

            var oldImage = product.ImageUrl;
            string? newImage = null;

            if (model.ImageFile != null)
            {
                newImage = await SaveImageAsync(model.ImageFile);
                product.ImageUrl = newImage;
            }

            try
            {
                await _productService.UpdateAsync(product);
            }
            catch (DbUpdateException)
            {
                DeleteImage(newImage);

                ModelState.AddModelError(string.Empty,
                    "Ürün güncellenemedi.");

                await LoadCategoriesAsync(model);
                return View(model);
            }

            if (newImage != null)
                DeleteImage(oldImage);

            TempData["Success"] = "Ürün başarıyla güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productService.GetByIdAsync(id);

            if (product == null)
                return NotFound();

            try
            {
                await _productService.DeleteAsync(product);

                DeleteImage(product.ImageUrl);

                TempData["Success"] = "Ürün başarıyla silindi.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "Ürün ilişkili kayıtlar nedeniyle silinemedi. " +
                    "Ürünü pasif duruma getirebilirsiniz.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadCategoriesAsync(
            ProductViewModel model)
        {
            var categories = await _categoryService.GetAllAsync();

            model.Categories = categories
                .Where(x => x.IsActive ||
                            x.Id == model.CategoryId)
                .OrderBy(x => x.Name)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name
                })
                .ToList();
        }

        private static string? NormalizeSku(string? sku)
        {
            return string.IsNullOrWhiteSpace(sku)
                ? null
                : sku.Trim();
        }

        private async Task ValidateProductAsync(
            ProductViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Name))
            {
                ModelState.AddModelError(nameof(model.Name),
                    "Ürün adı zorunludur.");
            }

            var category = await _categoryService
                .GetByIdAsync(model.CategoryId);

            if (category == null)
            {
                ModelState.AddModelError(nameof(model.CategoryId),
                    "Geçerli bir kategori seçiniz.");
            }

            var sku = NormalizeSku(model.SKU);

            if (sku != null)
            {
                var count = await _productService.CountAsync(
                    x => x.SKU == sku && x.Id != model.Id);

                if (count > 0)
                {
                    ModelState.AddModelError(nameof(model.SKU),
                        "Bu ürün kodu zaten kullanılıyor.");
                }
            }

            if (model.ImageFile != null)
            {
                var file = model.ImageFile;

                var extension = Path.GetExtension(file.FileName)
                    .ToLowerInvariant();

                var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };

                if (!allowed.Contains(extension))
                {
                    ModelState.AddModelError(nameof(model.ImageFile),
                        "Yalnızca JPG, PNG ve WEBP yükleyebilirsiniz.");
                }
                else if (file.Length == 0 ||
                         file.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError(nameof(model.ImageFile),
                        "Görsel boyutu 0 ile 5 MB arasında olmalıdır.");
                }
                else
                {
                    using var stream = file.OpenReadStream();
                    var header = new byte[12];
                    var read = await stream.ReadAsync(header);

                    bool valid = extension switch
                    {
                        ".jpg" or ".jpeg" =>
                            read >= 3 &&
                            header[0] == 0xFF &&
                            header[1] == 0xD8 &&
                            header[2] == 0xFF,

                        ".png" =>
                            read >= 8 &&
                            header.Take(8).SequenceEqual(
                                new byte[]
                                {
                                    137, 80, 78, 71,
                                    13, 10, 26, 10
                                }),

                        ".webp" =>
                            read >= 12 &&
                            System.Text.Encoding.ASCII
                                .GetString(header, 0, 4) == "RIFF" &&
                            System.Text.Encoding.ASCII
                                .GetString(header, 8, 4) == "WEBP",

                        _ => false
                    };

                    if (!valid)
                    {
                        ModelState.AddModelError(
                            nameof(model.ImageFile),
                            "Geçersiz görsel dosyası.");
                    }
                }
            }
        }

        private async Task<string> SaveImageAsync(IFormFile file)
        {
            var folder = Path.Combine(
                _environment.WebRootPath, "uploads", "products");

            Directory.CreateDirectory(folder);

            var extension = Path.GetExtension(file.FileName)
                .ToLowerInvariant();

            var fileName = Guid.NewGuid().ToString("N") + extension;

            var path = Path.Combine(folder, fileName);

            using var stream = new FileStream(
                path, FileMode.CreateNew);

            await file.CopyToAsync(stream);

            return "/uploads/products/" + fileName;
        }

        private void DeleteImage(string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
                return;

            if (!imageUrl.StartsWith("/uploads/products/"))
                return;

            var fileName = Path.GetFileName(imageUrl);

            var path = Path.Combine(
                _environment.WebRootPath,
                "uploads", "products", fileName);

            if (System.IO.File.Exists(path))
                System.IO.File.Delete(path);
        }
    }
}
