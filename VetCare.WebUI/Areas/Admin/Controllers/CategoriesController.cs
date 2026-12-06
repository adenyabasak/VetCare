
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCare.Business.Abstract;
using VetCare.Entities.Concrete;

namespace VetCare.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CategoriesController : Controller
    {
        private readonly IGenericService<Category> _categoryService;
        private readonly IGenericService<Product> _productService;

        public CategoriesController(
            IGenericService<Category> categoryService,
            IGenericService<Product> productService)
        {
            _categoryService = categoryService;
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllAsync();

            return View(categories.OrderBy(x => x.Name).ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Category());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Name,Description,IsActive")] Category category)
        {
            if (string.IsNullOrWhiteSpace(category.Name))
            {
                ModelState.AddModelError("Name",
                    "Kategori adı zorunludur.");
            }
            else
            {
                category.Name = category.Name.Trim();

                var exists = await _categoryService.CountAsync(
                    x => x.Name == category.Name);

                if (exists > 0)
                {
                    ModelState.AddModelError("Name",
                        "Bu kategori zaten mevcut.");
                }
            }

            if (!ModelState.IsValid)
                return View(category);

            await _categoryService.AddAsync(category);

            TempData["Success"] = "Kategori başarıyla eklendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);

            if (category == null)
                return NotFound();

            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Name,Description,IsActive")] Category model)
        {
            if (id != model.Id)
                return BadRequest();

            var category = await _categoryService.GetByIdAsync(id);

            if (category == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(model.Name))
            {
                ModelState.AddModelError("Name",
                    "Kategori adı zorunludur.");
            }
            else
            {
                model.Name = model.Name.Trim();

                var exists = await _categoryService.CountAsync(
                    x => x.Name == model.Name && x.Id != id);

                if (exists > 0)
                {
                    ModelState.AddModelError("Name",
                        "Bu kategori adı zaten kullanılıyor.");
                }
            }

            if (!ModelState.IsValid)
                return View(model);

            category.Name = model.Name;
            category.Description = model.Description;
            category.IsActive = model.IsActive;

            await _categoryService.UpdateAsync(category);

            TempData["Success"] = "Kategori başarıyla güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);

            if (category == null)
                return NotFound();

            var productCount = await _productService.CountAsync(
                x => x.CategoryId == id);

            if (productCount > 0)
            {
                TempData["Error"] =
                    "Bu kategoriye bağlı ürünler bulunduğu için silinemez.";

                return RedirectToAction(nameof(Index));
            }

            try
            {
                await _categoryService.DeleteAsync(category);

                TempData["Success"] = "Kategori başarıyla silindi.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Kategori silinemedi.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
