
using VetCare.Business.DTOs;
using VetCare.Entities.Concrete;

namespace VetCare.Business.Abstract
{
    public interface IOrderService
    {
        Task<int> CreateOrderAsync(
            int userId,
            CheckoutDto model);

        Task<List<Order>> GetUserOrdersAsync(
            int userId);

        Task<Order?> GetUserOrderAsync(
            int userId,
            int orderId);
    }
}
