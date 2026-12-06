
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetCare.Business.Abstract;
using VetCare.Entities.Concrete;
using VetCare.Entities.Enums;
using VetCare.WebUI.ViewModels;

namespace VetCare.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AppointmentsController : Controller
    {
        private readonly IGenericService<Appointment> _appointmentService;
        private readonly IGenericService<Pet> _petService;
        private readonly IGenericService<Veterinarian> _veterinarianService;

        public AppointmentsController(
            IGenericService<Appointment> appointmentService,
            IGenericService<Pet> petService,
            IGenericService<Veterinarian> veterinarianService)
        {
            _appointmentService = appointmentService;
            _petService = petService;
            _veterinarianService = veterinarianService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            DateTime? date,
            int? veterinarianId,
            AppointmentStatus? status)
        {
            var appointments =
                await _appointmentService.GetAllAsync(
                    null,
                    x => x.Pet,
                    x => x.Pet.PetOwner,
                    x => x.Veterinarian.AppUser);

            var query = appointments.AsEnumerable();

            if (date.HasValue)
            {
                query = query.Where(x =>
                    x.AppointmentDate.Date == date.Value.Date);
            }

            if (veterinarianId.HasValue)
            {
                query = query.Where(x =>
                    x.VeterinarianId == veterinarianId.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(x =>
                    x.Status == status.Value);
            }

            await LoadSelectListsAsync(
                veterinarianId: veterinarianId);

            ViewBag.Date = date?.ToString("yyyy-MM-dd");
            ViewBag.Status = status;

            return View(query
                .OrderByDescending(x => x.AppointmentDate)
                .ToList());
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadSelectListsAsync();

            return View(new AppointmentViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            AppointmentViewModel model)
        {
            model.Id = 0;

            if (ModelState.IsValid)
            {
                await ValidateAppointmentAsync(model, true);
            }

            if (!ModelState.IsValid)
            {
                await LoadSelectListsAsync(
                    model.PetId,
                    model.VeterinarianId);

                return View(model);
            }

            var appointment = new Appointment();

            MapToEntity(model, appointment);

            try
            {
                await _appointmentService.AddAsync(appointment);

                TempData["Success"] =
                    "Randevu başarıyla oluşturuldu.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty,
                    "Randevu kaydedilemedi.");

                await LoadSelectListsAsync(
                    model.PetId,
                    model.VeterinarianId);

                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var appointment =
                await _appointmentService.GetByIdAsync(id);

            if (appointment == null)
                return NotFound();

            var model = new AppointmentViewModel
            {
                Id = appointment.Id,
                PetId = appointment.PetId,
                VeterinarianId = appointment.VeterinarianId,
                AppointmentDate = appointment.AppointmentDate,
                DurationMinutes = appointment.DurationMinutes,
                Reason = appointment.Reason,
                Notes = appointment.Notes,
                Status = appointment.Status,
                IsActive = appointment.IsActive
            };

            await LoadSelectListsAsync(
                model.PetId,
                model.VeterinarianId);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            AppointmentViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            var appointment =
                await _appointmentService.GetByIdAsync(id);

            if (appointment == null)
                return NotFound();

            if (ModelState.IsValid)
            {
                await ValidateAppointmentAsync(model, false);
            }

            if (!ModelState.IsValid)
            {
                await LoadSelectListsAsync(
                    model.PetId,
                    model.VeterinarianId);

                return View(model);
            }

            MapToEntity(model, appointment);

            try
            {
                await _appointmentService.UpdateAsync(appointment);

                TempData["Success"] =
                    "Randevu başarıyla güncellendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty,
                    "Randevu güncellenemedi.");

                await LoadSelectListsAsync(
                    model.PetId,
                    model.VeterinarianId);

                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var appointment =
                await _appointmentService.GetByIdAsync(id);

            if (appointment == null)
                return NotFound();

            try
            {
                await _appointmentService.DeleteAsync(appointment);

                TempData["Success"] =
                    "Randevu başarıyla silindi.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "Randevu silinemedi. İlişkili kayıtları kontrol ediniz.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadSelectListsAsync(
            int? petId = null,
            int? veterinarianId = null)
        {
            var pets = await _petService.GetAllAsync(
                x => (x.IsActive && !x.IsDeceased)
                     || x.Id == petId,
                x => x.PetOwner);

            var veterinarians =
                await _veterinarianService.GetAllAsync(
                    x => (x.IsActive && x.AppUser.IsActive)
                         || x.Id == veterinarianId,
                    x => x.AppUser);

            ViewBag.Pets = new SelectList(
                pets.OrderBy(x => x.Name).Select(x => new
                {
                    x.Id,
                    FullName = x.Name + " - " +
                               x.PetOwner.FirstName + " " +
                               x.PetOwner.LastName
                }),
                "Id",
                "FullName",
                petId);

            ViewBag.Veterinarians = new SelectList(
                veterinarians
                    .OrderBy(x => x.AppUser.FirstName)
                    .Select(x => new
                    {
                        x.Id,
                        FullName = x.Title + " " +
                                   x.AppUser.FirstName + " " +
                                   x.AppUser.LastName
                    }),
                "Id",
                "FullName",
                veterinarianId);
        }

        private async Task ValidateAppointmentAsync(
            AppointmentViewModel model,
            bool isCreate)
        {
            if (!Enum.IsDefined(model.Status))
            {
                ModelState.AddModelError(
                    nameof(model.Status),
                    "Geçerli bir randevu durumu seçiniz.");
            }

            if (isCreate &&
                model.AppointmentDate < DateTime.Now)
            {
                ModelState.AddModelError(
                    nameof(model.AppointmentDate),
                    "Geçmiş bir tarihe randevu oluşturulamaz.");
            }

            var pet = await _petService.GetByIdAsync(
                model.PetId);

            if (pet == null)
            {
                ModelState.AddModelError(
                    nameof(model.PetId),
                    "Hasta bulunamadı.");
            }
            else if (isCreate ||
                     (model.IsActive &&
                      IsBlockingStatus(model.Status)))
            {
                if (!pet.IsActive || pet.IsDeceased)
                {
                    ModelState.AddModelError(
                        nameof(model.PetId),
                        "Bu hasta için aktif randevu oluşturulamaz.");
                }
            }

            var veterinarians =
                await _veterinarianService.GetAllAsync(
                    x => x.Id == model.VeterinarianId,
                    x => x.AppUser);

            var veterinarian = veterinarians.FirstOrDefault();

            if (veterinarian == null)
            {
                ModelState.AddModelError(
                    nameof(model.VeterinarianId),
                    "Veteriner hekim bulunamadı.");
            }
            else if (isCreate ||
                     (model.IsActive &&
                      IsBlockingStatus(model.Status)))
            {
                if (!veterinarian.IsActive ||
                    !veterinarian.AppUser.IsActive)
                {
                    ModelState.AddModelError(
                        nameof(model.VeterinarianId),
                        "Veteriner hekim aktif değildir.");
                }
            }

            if (!ModelState.IsValid)
                return;

            if (!model.IsActive ||
                !IsBlockingStatus(model.Status))
                return;

            var startDate = model.AppointmentDate;

            var endDate = startDate.AddMinutes(
                model.DurationMinutes);

            var appointments =
                await _appointmentService.GetAllAsync(
                    x => x.Id != model.Id &&
                         x.IsActive &&
                         (x.VeterinarianId == model.VeterinarianId ||
                          x.PetId == model.PetId) &&
                         (x.Status == AppointmentStatus.Pending ||
                          x.Status == AppointmentStatus.Confirmed ||
                          x.Status == AppointmentStatus.InProgress) &&
                         x.AppointmentDate < endDate);

            var conflicts = appointments.Where(x =>
                startDate < x.AppointmentDate
                    .AddMinutes(x.DurationMinutes))
                .ToList();

            if (conflicts.Any(x =>
                x.VeterinarianId == model.VeterinarianId))
            {
                ModelState.AddModelError(
                    nameof(model.AppointmentDate),
                    "Veteriner hekimin seçilen saat aralığında başka bir randevusu bulunmaktadır.");
            }

            if (conflicts.Any(x =>
                x.PetId == model.PetId))
            {
                ModelState.AddModelError(
                    nameof(model.AppointmentDate),
                    "Hastanın seçilen saat aralığında başka bir randevusu bulunmaktadır.");
            }
        }

        private static bool IsBlockingStatus(
            AppointmentStatus status)
        {
            return status == AppointmentStatus.Pending ||
                   status == AppointmentStatus.Confirmed ||
                   status == AppointmentStatus.InProgress;
        }

        private static void MapToEntity(
            AppointmentViewModel model,
            Appointment appointment)
        {
            appointment.PetId = model.PetId;
            appointment.VeterinarianId = model.VeterinarianId;
            appointment.AppointmentDate = model.AppointmentDate;
            appointment.DurationMinutes = model.DurationMinutes;
            appointment.Reason = model.Reason.Trim();
            appointment.Notes = model.Notes;
            appointment.Status = model.Status;
            appointment.IsActive = model.IsActive;
        }
    }
}
