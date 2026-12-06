
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCare.Business.Abstract;
using VetCare.Entities.Concrete;

namespace VetCare.WebUI.Controllers
{
    [Authorize(Roles = "Customer")]
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly UserManager<AppUser> _userManager;

        public CartController(
            ICartService cartService,
            UserManager<AppUser> userManager)
        {
            _cartService = cartService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null || !user.IsActive)
                return Forbid();

            var cart = await _cartService.GetCartAsync(user.Id);

            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(
            int productId,
            int quantity = 1)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null || !user.IsActive)
                return Forbid();

            if (!ModelState.IsValid)
                return BadRequest();

            try
            {
                await _cartService.AddToCartAsync(
                    user.Id, productId, quantity);

                TempData["Success"] =
                    "Ürün sepetinize eklendi.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "Ürün sepete eklenemedi. Tekrar deneyiniz.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(
            int cartItemId,
            int quantity)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null || !user.IsActive)
                return Forbid();

            if (!ModelState.IsValid)
                return BadRequest();

            try
            {
                await _cartService.UpdateQuantityAsync(
                    user.Id, cartItemId, quantity);

                TempData["Success"] =
                    "Sepetiniz güncellendi.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "Sepet güncellenemedi.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int cartItemId)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null || !user.IsActive)
                return Forbid();

            if (!ModelState.IsValid)
                return BadRequest();

            try
            {
                await _cartService.RemoveFromCartAsync(
                    user.Id, cartItemId);

                TempData["Success"] =
                    "Ürün sepetinizden kaldırıldı.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "Ürün sepetten kaldırılamadı.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Clear()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null || !user.IsActive)
                return Forbid();

            try
            {
                await _cartService.ClearCartAsync(user.Id);

                TempData["Success"] =
                    "Sepetiniz temizlendi.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "Sepet temizlenemedi.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
