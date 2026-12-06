
using VetCare.Business.Abstract;
using VetCare.DataAccess.Abstract;
using VetCare.Entities.Concrete;

namespace VetCare.Business.Concrete
{
    public class ProductService
        : GenericService<Product>, IProductService
    {
        private readonly IGenericRepository<Product> _repository;

        public ProductService(
            IGenericRepository<Product> repository)
            : base(repository)
        {
            _repository = repository;
        }

        public async Task<List<Product>> GetFilteredProductsAsync(
            string? search = null,
            int? categoryId = null,
            string? brand = null,
            decimal? minPrice = null,
            decimal? maxPrice = null)
        {
            search = search?.Trim();
            brand = brand?.Trim();

            return await _repository.GetAllAsync(
                x =>
                    (string.IsNullOrEmpty(search) ||
                        x.Name.Contains(search) ||
                        x.Description.Contains(search)) &&

                    (!categoryId.HasValue ||
                        x.CategoryId == categoryId.Value) &&

                    (string.IsNullOrEmpty(brand) ||
                        x.Brand == brand) &&

                    (!minPrice.HasValue ||
                        x.Price >= minPrice.Value) &&

                    (!maxPrice.HasValue ||
                        x.Price <= maxPrice.Value),

                x => x.Category);
        }

        public async Task<List<Product>> GetShopProductsAsync(
            string? search = null,
            int? categoryId = null,
            string? brand = null,
            decimal? minPrice = null,
            decimal? maxPrice = null)
        {
            search = search?.Trim();
            brand = brand?.Trim();

            return await _repository.GetAllAsync(
                x =>
                    x.IsActive &&
                    x.Category.IsActive &&

                    (string.IsNullOrEmpty(search) ||
                        x.Name.Contains(search) ||
                        x.Description.Contains(search) ||
                        (x.Brand != null &&
                         x.Brand.Contains(search))) &&

                    (!categoryId.HasValue ||
                        x.CategoryId == categoryId.Value) &&

                    (string.IsNullOrEmpty(brand) ||
                        x.Brand == brand) &&

                    (!minPrice.HasValue ||
                        x.Price >= minPrice.Value) &&

                    (!maxPrice.HasValue ||
                        x.Price <= maxPrice.Value),

                x => x.Category);
        }

        public async Task<List<Product>> GetFeaturedProductsAsync()
        {
            return await _repository.GetAllAsync(
                x => x.IsFeatured && x.StockQuantity > 0,
                x => x.Category);
        }

        public async Task<List<Product>> GetLowStockProductsAsync()
        {
            return await _repository.GetAllAsync(
                x => x.StockQuantity <= x.CriticalStockLevel,
                x => x.Category);
        }
    }
}
