
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCare.Business.Abstract;
using VetCare.DataAccess.Context;
using VetCare.Entities.Concrete;
using VetCare.WebUI.ViewModels;

namespace VetCare.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class VeterinariansController : Controller
    {
        private readonly IGenericService<Veterinarian> _veterinarianService;
        private readonly UserManager<AppUser> _userManager;
        private readonly VetCareDbContext _context;

        public VeterinariansController(
            IGenericService<Veterinarian> veterinarianService,
            UserManager<AppUser> userManager,
            VetCareDbContext context)
        {
            _veterinarianService = veterinarianService;
            _userManager = userManager;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? search)
        {
            var veterinarians =
                await _veterinarianService.GetAllAsync(
                    null, x => x.AppUser);

            var query = veterinarians.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x =>
                    (x.AppUser.FirstName + " " +
                     x.AppUser.LastName).Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase) ||

                    (x.Specialization != null &&
                     x.Specialization.Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase)) ||

                    (x.AppUser.Email != null &&
                     x.AppUser.Email.Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase)));
            }

            ViewBag.Search = search;

            return View(query
                .OrderByDescending(x => x.Id)
                .ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new VeterinarianViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            VeterinarianViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Password))
            {
                ModelState.AddModelError(
                    nameof(model.Password),
                    "Şifre zorunludur.");
            }

            if (!ModelState.IsValid)
                return View(model);

            var existingUser = await _userManager
                .FindByEmailAsync(model.Email.Trim());

            if (existingUser != null)
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "Bu e-posta adresi zaten kayıtlıdır.");

                return View(model);
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var user = new AppUser
                {
                    FirstName = model.FirstName.Trim(),
                    LastName = model.LastName.Trim(),
                    UserName = model.Email.Trim(),
                    Email = model.Email.Trim(),
                    PhoneNumber = model.PhoneNumber,
                    IsActive = model.IsActive
                };

                var result = await _userManager.CreateAsync(
                    user, model.Password!);

                if (!result.Succeeded)
                {
                    AddIdentityErrors(result);

                    await transaction.RollbackAsync();

                    return View(model);
                }

                var roleResult =
                    await _userManager.AddToRoleAsync(
                        user, "Veterinarian");

                if (!roleResult.Succeeded)
                {
                    AddIdentityErrors(roleResult);

                    await transaction.RollbackAsync();

                    return View(model);
                }

                var veterinarian = new Veterinarian
                {
                    AppUserId = user.Id
                };

                MapToEntity(model, veterinarian);

                await _veterinarianService.AddAsync(
                    veterinarian);

                await transaction.CommitAsync();

                TempData["Success"] =
                    "Veteriner hekim başarıyla eklendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();

                ModelState.AddModelError(string.Empty,
                    "Veteriner hekim kaydedilemedi.");

                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var veterinarian =
                await _veterinarianService.GetByIdAsync(id);

            if (veterinarian == null)
                return NotFound();

            var user = await _userManager.FindByIdAsync(
                veterinarian.AppUserId.ToString());

            if (user == null)
                return NotFound();

            var model = new VeterinarianViewModel
            {
                Id = veterinarian.Id,
                AppUserId = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber,
                Title = veterinarian.Title,
                Specialization = veterinarian.Specialization,
                DiplomaNumber = veterinarian.DiplomaNumber,
                Biography = veterinarian.Biography,
                HireDate = veterinarian.HireDate,
                ExaminationFee = veterinarian.ExaminationFee,
                IsActive = veterinarian.IsActive
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, VeterinarianViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var veterinarian =
                await _veterinarianService.GetByIdAsync(id);

            if (veterinarian == null)
                return NotFound();

            var user = await _userManager.FindByIdAsync(
                veterinarian.AppUserId.ToString());

            if (user == null)
                return NotFound();

            var existingUser = await _userManager
                .FindByEmailAsync(model.Email.Trim());

            if (existingUser != null &&
                existingUser.Id != user.Id)
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "Bu e-posta adresi zaten kullanılmaktadır.");

                return View(model);
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                user.FirstName = model.FirstName.Trim();
                user.LastName = model.LastName.Trim();
                user.Email = model.Email.Trim();
                user.UserName = model.Email.Trim();
                user.PhoneNumber = model.PhoneNumber;
                user.IsActive = model.IsActive;

                var result =
                    await _userManager.UpdateAsync(user);

                if (!result.Succeeded)
                {
                    AddIdentityErrors(result);

                    await transaction.RollbackAsync();

                    return View(model);
                }

                if (!string.IsNullOrWhiteSpace(model.Password))
                {
                    var token = await _userManager
                        .GeneratePasswordResetTokenAsync(user);

                    var passwordResult = await _userManager
                        .ResetPasswordAsync(
                            user, token, model.Password);

                    if (!passwordResult.Succeeded)
                    {
                        AddIdentityErrors(passwordResult);

                        await transaction.RollbackAsync();

                        return View(model);
                    }
                }

                MapToEntity(model, veterinarian);

                await _veterinarianService.UpdateAsync(
                    veterinarian);

                await transaction.CommitAsync();

                TempData["Success"] =
                    "Veteriner hekim başarıyla güncellendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();

                ModelState.AddModelError(string.Empty,
                    "Veteriner hekim güncellenemedi.");

                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var veterinarian =
                await _veterinarianService.GetByIdAsync(id);

            if (veterinarian == null)
                return NotFound();

            var user = await _userManager.FindByIdAsync(
                veterinarian.AppUserId.ToString());

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                await _veterinarianService.DeleteAsync(
                    veterinarian);

                if (user != null)
                {
                    user.IsActive = false;

                    var result =
                        await _userManager.UpdateAsync(user);

                    if (!result.Succeeded)
                    {
                        await transaction.RollbackAsync();

                        TempData["Error"] =
                            "Kullanıcı hesabı güncellenemedi.";

                        return RedirectToAction(nameof(Index));
                    }

                    var roleResult =
                        await _userManager.RemoveFromRoleAsync(
                            user, "Veterinarian");

                    if (!roleResult.Succeeded)
                    {
                        await transaction.RollbackAsync();

                        TempData["Error"] =
                            "Kullanıcı rolü güncellenemedi.";

                        return RedirectToAction(nameof(Index));
                    }
                }

                await transaction.CommitAsync();

                TempData["Success"] =
                    "Veteriner hekim başarıyla silindi.";
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();

                TempData["Error"] =
                    "Veteriner hekim silinemedi. İlişkili kayıtları kontrol ediniz.";
            }

            return RedirectToAction(nameof(Index));
        }

        private static void MapToEntity(
            VeterinarianViewModel model,
            Veterinarian veterinarian)
        {
            veterinarian.Title = model.Title.Trim();
            veterinarian.Specialization = model.Specialization;
            veterinarian.DiplomaNumber = model.DiplomaNumber;
            veterinarian.Biography = model.Biography;
            veterinarian.HireDate = model.HireDate;
            veterinarian.ExaminationFee = model.ExaminationFee;
            veterinarian.IsActive = model.IsActive;
        }

        private void AddIdentityErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(
                    string.Empty, error.Description);
            }
        }
    }
}
