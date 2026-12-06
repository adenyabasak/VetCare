
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VetCare.Entities.Concrete;

namespace VetCare.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<AppUser> _userManager;

        public UsersController(
            UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            string? search,
            bool? isActive)
        {
            var customers =
                await _userManager.GetUsersInRoleAsync("Customer");

            var users = customers.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                users = users.Where(x =>
                    $"{x.FirstName} {x.LastName}"
                        .Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (x.Email ?? string.Empty)
                        .Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (x.PhoneNumber ?? string.Empty)
                        .Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            if (isActive.HasValue)
            {
                users = users.Where(
                    x => x.IsActive == isActive.Value);
            }

            ViewBag.Search = search;
            ViewBag.IsActive = isActive;

            ViewBag.TotalCustomers = customers.Count;

            ViewBag.ActiveCustomers =
                customers.Count(x => x.IsActive);

            ViewBag.PassiveCustomers =
                customers.Count(x => !x.IsActive);

            return View(
                users.OrderByDescending(x => x.CreatedDate)
                     .ToList());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            var user = await _userManager.FindByIdAsync(
                id.ToString());

            if (user == null)
                return NotFound();

            if (!await _userManager.IsInRoleAsync(user, "Customer") ||
                await _userManager.IsInRoleAsync(user, "Admin") ||
                await _userManager.IsInRoleAsync(user, "Veterinarian"))
            {
                return Forbid();
            }

            if (_userManager.GetUserId(User) == user.Id.ToString())
                return Forbid();

            user.IsActive = !user.IsActive;

           
            user.SecurityStamp = Guid.NewGuid().ToString();

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                TempData["Success"] = user.IsActive
                    ? "Müşteri hesabı aktif hale getirildi."
                    : "Müşteri hesabı pasif hale getirildi.";
            }
            else
            {
                TempData["Error"] =
                    "Müşteri hesabı güncellenemedi.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
