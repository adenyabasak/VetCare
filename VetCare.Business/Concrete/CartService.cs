
using VetCare.Business.Abstract;
using VetCare.DataAccess.Abstract;
using VetCare.Entities.Concrete;

namespace VetCare.Business.Concrete
{
    public class CartService : ICartService
    {
        private readonly IGenericRepository<Cart> _cartRepository;
        private readonly IGenericRepository<CartItem> _cartItemRepository;
        private readonly IGenericRepository<Product> _productRepository;

        public CartService(
            IGenericRepository<Cart> cartRepository,
            IGenericRepository<CartItem> cartItemRepository,
            IGenericRepository<Product> productRepository)
        {
            _cartRepository = cartRepository;
            _cartItemRepository = cartItemRepository;
            _productRepository = productRepository;
        }

        public async Task<Cart?> GetCartAsync(int userId)
        {
            var cart = await _cartRepository.GetAsync(
                x => x.AppUserId == userId);

            if (cart == null)
                return null;

            cart.CartItems =
                await _cartItemRepository.GetAllAsync(
                    x => x.CartId == cart.Id,
                    x => x.Product,
                    x => x.Product.Category);

            return cart;
        }

        public async Task AddToCartAsync(
            int userId,
            int productId,
            int quantity = 1)
        {
            if (quantity <= 0)
            {
                throw new InvalidOperationException(
                    "Ürün adedi en az 1 olmalıdır.");
            }

            var product = await _productRepository.GetAsync(
                x => x.Id == productId,
                x => x.Category);

            if (product == null ||
                !product.IsActive ||
                !product.Category.IsActive)
            {
                throw new InvalidOperationException(
                    "Ürün satışa uygun değildir.");
            }

            if (product.StockQuantity < quantity)
            {
                throw new InvalidOperationException(
                    "Yeterli stok bulunmamaktadır.");
            }

            var cart = await _cartRepository.GetAsync(
                x => x.AppUserId == userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    AppUserId = userId,
                    IsActive = true
                };

                await _cartRepository.AddAsync(cart);
                await _cartRepository.SaveChangesAsync();
            }

            var cartItem = await _cartItemRepository.GetAsync(
                x => x.CartId == cart.Id &&
                     x.ProductId == productId);

            if (cartItem != null)
            {
                if (quantity >
                    product.StockQuantity - cartItem.Quantity)
                {
                    throw new InvalidOperationException(
                        "Sepetinizdeki toplam ürün adedi stok miktarını aşamaz.");
                }

                cartItem.Quantity += quantity;

                _cartItemRepository.Update(cartItem);
            }
            else
            {
                cartItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = productId,
                    Quantity = quantity,
                    IsActive = true
                };

                await _cartItemRepository.AddAsync(cartItem);
            }

            await _cartItemRepository.SaveChangesAsync();
        }

        public async Task UpdateQuantityAsync(
            int userId,
            int cartItemId,
            int quantity)
        {
            if (quantity <= 0)
            {
                throw new InvalidOperationException(
                    "Ürün adedi en az 1 olmalıdır.");
            }

            var cartItem = await _cartItemRepository.GetAsync(
                x => x.Id == cartItemId &&
                     x.Cart.AppUserId == userId,
                x => x.Product,
                x => x.Product.Category);

            if (cartItem == null)
            {
                throw new InvalidOperationException(
                    "Sepet ürünü bulunamadı.");
            }

            if (!cartItem.Product.IsActive ||
                !cartItem.Product.Category.IsActive)
            {
                throw new InvalidOperationException(
                    "Bu ürün artık satışta değildir.");
            }

            if (quantity > cartItem.Product.StockQuantity)
            {
                throw new InvalidOperationException(
                    "Yeterli stok bulunmamaktadır.");
            }

            cartItem.Quantity = quantity;

            _cartItemRepository.Update(cartItem);

            await _cartItemRepository.SaveChangesAsync();
        }

        public async Task RemoveFromCartAsync(
            int userId,
            int cartItemId)
        {
            var cartItem = await _cartItemRepository.GetAsync(
                x => x.Id == cartItemId &&
                     x.Cart.AppUserId == userId);

            if (cartItem == null)
            {
                throw new InvalidOperationException(
                    "Sepet ürünü bulunamadı.");
            }

            _cartItemRepository.Delete(cartItem);

            await _cartItemRepository.SaveChangesAsync();
        }

        public async Task ClearCartAsync(int userId)
        {
            var cartItems =
                await _cartItemRepository.GetAllAsync(
                    x => x.Cart.AppUserId == userId);

            foreach (var item in cartItems)
            {
                _cartItemRepository.Delete(item);
            }

            await _cartItemRepository.SaveChangesAsync();
        }

        public async Task<int> GetCartItemCountAsync(int userId)
        {
            var cartItems =
                await _cartItemRepository.GetAllAsync(
                    x => x.Cart.AppUserId == userId);

            return cartItems.Sum(x => x.Quantity);
        }

        public async Task<decimal> GetCartTotalAsync(int userId)
        {
            var cartItems =
                await _cartItemRepository.GetAllAsync(
                    x => x.Cart.AppUserId == userId,
                    x => x.Product);

            return cartItems.Sum(
                x => x.Quantity * x.Product.Price);
        }
    }
}
