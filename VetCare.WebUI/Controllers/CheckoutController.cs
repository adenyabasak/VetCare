
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCare.Business.Abstract;
using VetCare.Business.DTOs;
using VetCare.Entities.Concrete;

namespace VetCare.WebUI.Controllers
{
    [Authorize(Roles = "Customer")]
    public class CheckoutController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IOrderService _orderService;
        private readonly UserManager<AppUser> _userManager;

        public CheckoutController(
            ICartService cartService,
            IOrderService orderService,
            UserManager<AppUser> userManager)
        {
            _cartService = cartService;
            _orderService = orderService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null || !user.IsActive)
                return Forbid();

            var cart = await _cartService.GetCartAsync(user.Id);

            if (cart == null || !cart.CartItems.Any())
            {
                TempData["Error"] = "Sepetiniz boş.";

                return RedirectToAction("Index", "Cart");
            }

            ViewBag.Cart = cart;

            var model = new CheckoutDto
            {
                RecipientName =
                    $"{user.FirstName} {user.LastName}".Trim(),

                PhoneNumber = user.PhoneNumber ?? string.Empty
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(
            CheckoutDto model,
            bool acceptSimulation)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null || !user.IsActive)
                return Forbid();

            if (!acceptSimulation)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Test ödeme işlemini onaylamalısınız.");
            }

            if (!ModelState.IsValid)
            {
                var invalidCart =
                    await _cartService.GetCartAsync(user.Id);

                if (invalidCart == null ||
                    !invalidCart.CartItems.Any())
                {
                    TempData["Error"] = "Sepetiniz boş.";

                    return RedirectToAction("Index", "Cart");
                }

                ViewBag.Cart = invalidCart;

                return View(model);
            }

            try
            {
                var orderId =
                    await _orderService.CreateOrderAsync(
                        user.Id, model);

                return RedirectToAction(
                    nameof(Success),
                    new { id = orderId });
            }
            catch (ValidationException ex)
            {
                ModelState.AddModelError(
                    string.Empty, ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(
                    string.Empty, ex.Message);
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Sipariş oluşturulamadı. Stok bilgilerini kontrol ederek tekrar deneyiniz.");
            }
            catch (System.Data.Common.DbException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Veritabanı işlemi tamamlanamadı. Tekrar deneyiniz.");
            }

            var cart = await _cartService.GetCartAsync(user.Id);

            if (cart == null || !cart.CartItems.Any())
            {
                TempData["Error"] =
                    "Sepetiniz boş. Siparişlerinizi kontrol ediniz.";

                return RedirectToAction("Index", "Cart");
            }

            ViewBag.Cart = cart;

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Success(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null || !user.IsActive)
                return Forbid();

            var order =
                await _orderService.GetUserOrderAsync(
                    user.Id, id);

            if (order == null)
                return NotFound();

            return View(order);
        }
    }
}
