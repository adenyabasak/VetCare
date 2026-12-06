
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCare.Business.Abstract;
using VetCare.Entities.Concrete;
using VetCare.WebUI.ViewModels;

namespace VetCare.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PetOwnersController : Controller
    {
        private readonly IGenericService<PetOwner> _petOwnerService;

        public PetOwnersController(
            IGenericService<PetOwner> petOwnerService)
        {
            _petOwnerService = petOwnerService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? search)
        {
            var owners = await _petOwnerService.GetAllAsync();

            var query = owners.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x =>
                    (x.FirstName + " " + x.LastName)
                        .Contains(search,
                            StringComparison.OrdinalIgnoreCase) ||
                    x.PhoneNumber.Contains(search) ||
                    (x.Email != null &&
                     x.Email.Contains(search,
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
            return View(new PetOwnerViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            PetOwnerViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var owner = new PetOwner
            {
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                PhoneNumber = model.PhoneNumber.Trim(),
                Email = model.Email,
                City = model.City,
                District = model.District,
                Address = model.Address,
                Notes = model.Notes,
                IsActive = model.IsActive
            };

            try
            {
                await _petOwnerService.AddAsync(owner);
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty,
                    "Hasta sahibi kaydedilemedi.");

                return View(model);
            }

            TempData["Success"] =
                "Hasta sahibi başarıyla eklendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var owner = await _petOwnerService.GetByIdAsync(id);

            if (owner == null)
                return NotFound();

            var model = new PetOwnerViewModel
            {
                Id = owner.Id,
                FirstName = owner.FirstName,
                LastName = owner.LastName,
                PhoneNumber = owner.PhoneNumber,
                Email = owner.Email,
                City = owner.City,
                District = owner.District,
                Address = owner.Address,
                Notes = owner.Notes,
                IsActive = owner.IsActive
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, PetOwnerViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            var owner = await _petOwnerService.GetByIdAsync(id);

            if (owner == null)
                return NotFound();

            owner.FirstName = model.FirstName.Trim();
            owner.LastName = model.LastName.Trim();
            owner.PhoneNumber = model.PhoneNumber.Trim();
            owner.Email = model.Email;
            owner.City = model.City;
            owner.District = model.District;
            owner.Address = model.Address;
            owner.Notes = model.Notes;
            owner.IsActive = model.IsActive;

            try
            {
                await _petOwnerService.UpdateAsync(owner);
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty,
                    "Hasta sahibi güncellenemedi.");

                return View(model);
            }

            TempData["Success"] =
                "Hasta sahibi başarıyla güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var owner = await _petOwnerService.GetByIdAsync(id);

            if (owner == null)
                return NotFound();

            try
            {
                await _petOwnerService.DeleteAsync(owner);

                TempData["Success"] =
                    "Hasta sahibi başarıyla silindi.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "Hasta sahibi ilişkili kayıtlar nedeniyle silinemedi.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
