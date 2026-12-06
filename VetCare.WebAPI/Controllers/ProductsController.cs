
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCare.Business.Abstract;
using VetCare.Entities.Concrete;
using VetCare.WebAPI.DTOs;

namespace VetCare.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IGenericService<Product> _productService;
        private readonly IGenericService<Category> _categoryService;

        public ProductsController(
            IGenericService<Product> productService,
            IGenericService<Category> categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            string? search, int? categoryId)
        {
            var products = await _productService.GetAllAsync();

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

            var result = query
                .OrderByDescending(x => x.Id)
                .Select(MapToDto)
                .ToList();

            return Ok(result);
        }

        
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _productService.GetByIdAsync(id);

            if (product == null)
                return NotFound("Ürün bulunamadı.");

            return Ok(MapToDto(product));
        }

        
        [HttpPost]
        public async Task<IActionResult> Create(ProductDto model)
        {
            var error = await ValidateProductAsync(model, 0);

            if (error != null)
                return BadRequest(error);

            var product = new Product();

            MapToEntity(model, product);

            try
            {
                await _productService.AddAsync(product);
            }
            catch (DbUpdateException)
            {
                return Conflict("Ürün kaydedilemedi.");
            }

            return CreatedAtAction(
                nameof(GetById),
                new { id = product.Id },
                MapToDto(product));
        }

        
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id, ProductDto model)
        {
            var product = await _productService.GetByIdAsync(id);

            if (product == null)
                return NotFound("Ürün bulunamadı.");

            if (model.Id != 0 && model.Id != id)
                return BadRequest("Ürün ID bilgisi eşleşmiyor.");

            var error = await ValidateProductAsync(model, id);

            if (error != null)
                return BadRequest(error);

            MapToEntity(model, product);

            try
            {
                await _productService.UpdateAsync(product);
            }
            catch (DbUpdateException)
            {
                return Conflict("Ürün güncellenemedi.");
            }

            return Ok(MapToDto(product));
        }

        
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productService.GetByIdAsync(id);

            if (product == null)
                return NotFound("Ürün bulunamadı.");

            try
            {
                await _productService.DeleteAsync(product);
            }
            catch (DbUpdateException)
            {
                return Conflict(
                    "Ürün ilişkili kayıtlar nedeniyle silinemedi.");
            }

            return NoContent();
        }

        
        private async Task<string?> ValidateProductAsync(
            ProductDto model, int id)
        {
            if (string.IsNullOrWhiteSpace(model.Name))
                return "Ürün adı zorunludur.";

            var category = await _categoryService
                .GetByIdAsync(model.CategoryId);

            if (category == null)
                return "Geçerli bir kategori seçiniz.";

            var sku = NormalizeSku(model.SKU);

            if (sku != null)
            {
                var count = await _productService.CountAsync(
                    x => x.SKU == sku && x.Id != id);

                if (count > 0)
                    return "Bu ürün kodu zaten kullanılıyor.";
            }

            return null;
        }

      
        private static string? NormalizeSku(string? sku)
        {
            return string.IsNullOrWhiteSpace(sku)
                ? null
                : sku.Trim();
        }

        
        private static ProductDto MapToDto(Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Brand = product.Brand,
                SKU = product.SKU,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                CriticalStockLevel = product.CriticalStockLevel,
                ImageUrl = product.ImageUrl,
                IsFeatured = product.IsFeatured,
                IsActive = product.IsActive,
                CategoryId = product.CategoryId
            };
        }

        private static void MapToEntity(
            ProductDto model, Product product)
        {
            product.Name = model.Name.Trim();
            product.Description = model.Description;
            product.Brand = model.Brand;
            product.SKU = NormalizeSku(model.SKU);
            product.Price = model.Price;
            product.StockQuantity = model.StockQuantity;
            product.CriticalStockLevel = model.CriticalStockLevel;
            product.ImageUrl = model.ImageUrl;
            product.IsFeatured = model.IsFeatured;
            product.IsActive = model.IsActive;
            product.CategoryId = model.CategoryId;
        }
    }
}
