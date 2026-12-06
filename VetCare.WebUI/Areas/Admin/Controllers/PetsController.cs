
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetCare.Business.Abstract;
using VetCare.Entities.Concrete;
using VetCare.WebUI.ViewModels;

namespace VetCare.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PetsController : Controller
    {
        private readonly IGenericService<Pet> _petService;
        private readonly IGenericService<PetOwner> _petOwnerService;
        private readonly IGenericService<Species> _speciesService;
        private readonly IGenericService<Breed> _breedService;

        public PetsController(
            IGenericService<Pet> petService,
            IGenericService<PetOwner> petOwnerService,
            IGenericService<Species> speciesService,
            IGenericService<Breed> breedService)
        {
            _petService = petService;
            _petOwnerService = petOwnerService;
            _speciesService = speciesService;
            _breedService = breedService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            string? search, int? speciesId)
        {
            var pets = await _petService.GetAllAsync(
                null,
                x => x.PetOwner,
                x => x.Species,
                x => x.Breed!);

            var query = pets.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x =>
                    x.Name.Contains(search,
                        StringComparison.OrdinalIgnoreCase) ||
                    (x.PetOwner.FirstName + " " +
                     x.PetOwner.LastName).Contains(search,
                        StringComparison.OrdinalIgnoreCase) ||
                    (x.MicrochipNumber != null &&
                     x.MicrochipNumber.Contains(search)));
            }

            if (speciesId.HasValue && speciesId.Value > 0)
            {
                query = query.Where(x =>
                    x.SpeciesId == speciesId.Value);
            }

            var species = await _speciesService.GetAllAsync();

            ViewBag.Species = new SelectList(
                species.OrderBy(x => x.Name),
                "Id", "Name", speciesId);

            ViewBag.Search = search;
            ViewBag.SpeciesId = speciesId;

            return View(query
                .OrderByDescending(x => x.Id)
                .ToList());
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new PetViewModel();

            await LoadSelectListsAsync(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            PetViewModel model)
        {
            await ValidatePetAsync(model);

            if (!ModelState.IsValid)
            {
                await LoadSelectListsAsync(model);
                return View(model);
            }

            var pet = new Pet();

            MapToEntity(model, pet);

            try
            {
                await _petService.AddAsync(pet);
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty,
                    "Hasta kaydedilemedi.");

                await LoadSelectListsAsync(model);

                return View(model);
            }

            TempData["Success"] =
                "Hasta başarıyla eklendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var pet = await _petService.GetByIdAsync(id);

            if (pet == null)
                return NotFound();

            var model = new PetViewModel
            {
                Id = pet.Id,
                Name = pet.Name,
                BirthDate = pet.BirthDate,
                Gender = pet.Gender,
                Color = pet.Color,
                Weight = pet.Weight,
                MicrochipNumber = pet.MicrochipNumber,
                PassportNumber = pet.PassportNumber,
                IsNeutered = pet.IsNeutered,
                IsDeceased = pet.IsDeceased,
                Allergies = pet.Allergies,
                ChronicDiseases = pet.ChronicDiseases,
                Notes = pet.Notes,
                PetOwnerId = pet.PetOwnerId,
                SpeciesId = pet.SpeciesId,
                BreedId = pet.BreedId,
                IsActive = pet.IsActive
            };

            await LoadSelectListsAsync(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, PetViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            var pet = await _petService.GetByIdAsync(id);

            if (pet == null)
                return NotFound();

            await ValidatePetAsync(model);

            if (!ModelState.IsValid)
            {
                await LoadSelectListsAsync(model);
                return View(model);
            }

            MapToEntity(model, pet);

            try
            {
                await _petService.UpdateAsync(pet);
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty,
                    "Hasta bilgileri güncellenemedi.");

                await LoadSelectListsAsync(model);

                return View(model);
            }

            TempData["Success"] =
                "Hasta bilgileri başarıyla güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var pet = await _petService.GetByIdAsync(id);

            if (pet == null)
                return NotFound();

            try
            {
                await _petService.DeleteAsync(pet);

                TempData["Success"] =
                    "Hasta başarıyla silindi.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "Hasta ilişkili kayıtlar nedeniyle silinemedi.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetBreeds(int speciesId)
        {
            var breeds = await _breedService.GetAllAsync(
                x => x.SpeciesId == speciesId &&
                     x.IsActive);

            return Json(breeds
                .OrderBy(x => x.Name)
                .Select(x => new
                {
                    id = x.Id,
                    name = x.Name
                }));
        }

        private async Task LoadSelectListsAsync(
            PetViewModel model)
        {
            var owners = await _petOwnerService.GetAllAsync(
                x => x.IsActive || x.Id == model.PetOwnerId);

            var ownerList = owners
                .OrderBy(x => x.FirstName)
                .ThenBy(x => x.LastName)
                .Select(x => new
                {
                    x.Id,
                    FullName = x.FirstName + " " + x.LastName
                });

            ViewBag.PetOwners = new SelectList(
                ownerList,
                "Id", "FullName", model.PetOwnerId);

            var species = await _speciesService.GetAllAsync(
                x => x.IsActive || x.Id == model.SpeciesId);

            ViewBag.Species = new SelectList(
                species.OrderBy(x => x.Name),
                "Id", "Name", model.SpeciesId);

            var breeds = await _breedService.GetAllAsync(
                x => x.SpeciesId == model.SpeciesId &&
                     (x.IsActive || x.Id == model.BreedId));

            ViewBag.Breeds = new SelectList(
                breeds.OrderBy(x => x.Name),
                "Id", "Name", model.BreedId);
        }

        private async Task ValidatePetAsync(
            PetViewModel model)
        {
            if (model.BirthDate.HasValue &&
                model.BirthDate.Value.Date > DateTime.Today)
            {
                ModelState.AddModelError(
                    nameof(model.BirthDate),
                    "Doğum tarihi ileri bir tarih olamaz.");
            }

            if (!Enum.IsDefined(model.Gender))
            {
                ModelState.AddModelError(
                    nameof(model.Gender),
                    "Geçerli bir cinsiyet seçiniz.");
            }

            var owner = await _petOwnerService
                .GetByIdAsync(model.PetOwnerId);

            if (owner == null)
            {
                ModelState.AddModelError(
                    nameof(model.PetOwnerId),
                    "Geçerli bir hasta sahibi seçiniz.");
            }

            var species = await _speciesService
                .GetByIdAsync(model.SpeciesId);

            if (species == null)
            {
                ModelState.AddModelError(
                    nameof(model.SpeciesId),
                    "Geçerli bir hayvan türü seçiniz.");
            }

            if (model.BreedId.HasValue)
            {
                var breed = await _breedService
                    .GetByIdAsync(model.BreedId.Value);

                if (breed == null ||
                    breed.SpeciesId != model.SpeciesId)
                {
                    ModelState.AddModelError(
                        nameof(model.BreedId),
                        "Seçilen ırk, hayvan türüne ait olmalıdır.");
                }
            }

            if (!string.IsNullOrWhiteSpace(
                model.MicrochipNumber))
            {
                var chipNumber = model.MicrochipNumber.Trim();

                var count = await _petService.CountAsync(
                    x => x.MicrochipNumber == chipNumber &&
                         x.Id != model.Id);

                if (count > 0)
                {
                    ModelState.AddModelError(
                        nameof(model.MicrochipNumber),
                        "Bu mikroçip numarası zaten kayıtlıdır.");
                }
            }
        }

        private static void MapToEntity(
            PetViewModel model, Pet pet)
        {
            pet.Name = model.Name.Trim();
            pet.BirthDate = model.BirthDate;
            pet.Gender = model.Gender;
            pet.Color = model.Color;
            pet.Weight = model.Weight;

            pet.MicrochipNumber =
                string.IsNullOrWhiteSpace(model.MicrochipNumber)
                    ? null
                    : model.MicrochipNumber.Trim();

            pet.PassportNumber = model.PassportNumber;
            pet.IsNeutered = model.IsNeutered;
            pet.IsDeceased = model.IsDeceased;
            pet.Allergies = model.Allergies;
            pet.ChronicDiseases = model.ChronicDiseases;
            pet.Notes = model.Notes;
            pet.PetOwnerId = model.PetOwnerId;
            pet.SpeciesId = model.SpeciesId;
            pet.BreedId = model.BreedId;
            pet.IsActive = model.IsActive;
        }
    }
}
