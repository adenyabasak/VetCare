
using VetCare.Entities.Concrete;

namespace VetCare.Business.Abstract
{
    public interface ICartService
    {
        Task<Cart?> GetCartAsync(int userId);

        Task AddToCartAsync(
            int userId,
            int productId,
            int quantity = 1);

        Task UpdateQuantityAsync(
            int userId,
            int cartItemId,
            int quantity);

        Task RemoveFromCartAsync(
            int userId,
            int cartItemId);

        Task ClearCartAsync(int userId);

        Task<int> GetCartItemCountAsync(int userId);

        Task<decimal> GetCartTotalAsync(int userId);
    }
}
