
using VetCare.Entities.Concrete;

namespace VetCare.Business.Abstract
{
    public interface IProductService : IGenericService<Product>
    {
        Task<List<Product>> GetFilteredProductsAsync(
            string? search = null,
            int? categoryId = null,
            string? brand = null,
            decimal? minPrice = null,
            decimal? maxPrice = null);

        Task<List<Product>> GetShopProductsAsync(
            string? search = null,
            int? categoryId = null,
            string? brand = null,
            decimal? minPrice = null,
            decimal? maxPrice = null);

        Task<List<Product>> GetFeaturedProductsAsync();

        Task<List<Product>> GetLowStockProductsAsync();
    }
}
