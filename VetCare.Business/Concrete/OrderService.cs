
using System.ComponentModel.DataAnnotations;
using System.Data;
using Microsoft.EntityFrameworkCore;
using VetCare.Business.Abstract;
using VetCare.Business.DTOs;
using VetCare.DataAccess.Abstract;
using VetCare.DataAccess.Context;
using VetCare.Entities.Concrete;
using VetCare.Entities.Enums;

namespace VetCare.Business.Concrete
{
    public class OrderService : IOrderService
    {
        private readonly VetCareDbContext _context;

        private readonly IGenericRepository<Order> _orderRepository;
        private readonly IGenericRepository<OrderItem> _orderItemRepository;
        private readonly IGenericRepository<CartItem> _cartItemRepository;

        public OrderService(
            VetCareDbContext context,
            IGenericRepository<Order> orderRepository,
            IGenericRepository<OrderItem> orderItemRepository,
            IGenericRepository<CartItem> cartItemRepository)
        {
            _context = context;
            _orderRepository = orderRepository;
            _orderItemRepository = orderItemRepository;
            _cartItemRepository = cartItemRepository;
        }

        public async Task<int> CreateOrderAsync(
            int userId,
            CheckoutDto model)
        {
            Validator.ValidateObject(
                model,
                new ValidationContext(model),
                validateAllProperties: true);

            
            _context.ChangeTracker.Clear();

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var user = await _context.Set<AppUser>()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.Id == userId &&
                        x.IsActive);

                if (user == null)
                {
                    throw new InvalidOperationException(
                        "Kullanıcı hesabı aktif değildir.");
                }

                var cartItems =
                    await _cartItemRepository.GetAllAsync(
                        x => x.Cart.AppUserId == userId,
                        x => x.Product,
                        x => x.Product.Category);

                if (!cartItems.Any())
                {
                    throw new InvalidOperationException(
                        "Sepetiniz boş.");
                }

                foreach (var item in cartItems)
                {
                    if (!item.Product.IsActive ||
                        !item.Product.Category.IsActive)
                    {
                        throw new InvalidOperationException(
                            $"{item.Product.Name} artık satışta değildir.");
                    }

                    if (item.Quantity <= 0)
                    {
                        throw new InvalidOperationException(
                            "Geçersiz ürün adedi.");
                    }

                    if (item.Product.StockQuantity < item.Quantity)
                    {
                        throw new InvalidOperationException(
                            $"{item.Product.Name} için yeterli stok bulunmamaktadır.");
                    }

                    if (item.Product.Price <= 0)
                    {
                        throw new InvalidOperationException(
                            $"{item.Product.Name} için geçersiz ürün fiyatı.");
                    }
                }

                var totalAmount = cartItems.Sum(
                    x => x.Product.Price * x.Quantity);

                var now = DateTime.UtcNow;

                var order = new Order
                {
                    OrderNumber =
                        $"VC-{now:yyyyMMdd}-{Guid.NewGuid():N}",

                    AppUserId = userId,
                    OrderDate = now,
                    TotalAmount = totalAmount,

                    Status = OrderStatus.Confirmed,

                    RecipientName = model.RecipientName.Trim(),
                    PhoneNumber = model.PhoneNumber.Trim(),
                    City = model.City.Trim(),
                    District = model.District.Trim(),

                    ShippingAddress =
                        model.ShippingAddress.Trim(),

                    PostalCode = model.PostalCode?.Trim(),
                    Notes = model.Notes?.Trim(),

                    IsActive = true,
                    CreatedDate = now
                };

                foreach (var item in cartItems)
                {
                    var orderItem = new OrderItem
                    {
                        ProductId = item.ProductId,
                        ProductName = item.Product.Name,
                        Quantity = item.Quantity,
                        UnitPrice = item.Product.Price,

                        TotalPrice =
                            item.Product.Price * item.Quantity,

                        IsActive = true,
                        CreatedDate = now
                    };

                    order.OrderItems.Add(orderItem);

                    item.Product.StockQuantity -= item.Quantity;
                    item.Product.UpdatedDate = now;
                }

                order.Payment = new Payment
                {
                    Amount = totalAmount,
                    Method = PaymentMethod.CreditCard,
                    Status = PaymentStatus.Paid,
                    PaymentDate = now,

                    TransactionId =
                        $"SIM-{Guid.NewGuid():N}",

                    IsActive = true,
                    CreatedDate = now
                };

                await _orderRepository.AddAsync(order);

                foreach (var item in cartItems)
                {
                    _cartItemRepository.Delete(item);
                }

                await _orderRepository.SaveChangesAsync();

                await transaction.CommitAsync();

                return order.Id;
            }
            catch
            {
                try
                {
                    await transaction.RollbackAsync();
                }
                catch (InvalidOperationException)
                {
                    
                }
                catch (System.Data.Common.DbException)
                {
                    
                }
                finally
                {
                    _context.ChangeTracker.Clear();
                }

                throw;
            }
        }

        public async Task<List<Order>> GetUserOrdersAsync(
            int userId)
        {
            var orders =
                await _orderRepository.GetAllAsync(
                    x => x.AppUserId == userId,
                    x => x.OrderItems,
                    x => x.Payment);

            return orders
                .OrderByDescending(x => x.OrderDate)
                .ToList();
        }

        public async Task<Order?> GetUserOrderAsync(
            int userId,
            int orderId)
        {
            var order =
                await _orderRepository.GetAsync(
                    x => x.Id == orderId &&
                         x.AppUserId == userId,
                    x => x.Payment);

            if (order == null)
                return null;

            order.OrderItems =
                await _orderItemRepository.GetAllAsync(
                    x => x.OrderId == order.Id,
                    x => x.Product);

            return order;
        }
    }
}
