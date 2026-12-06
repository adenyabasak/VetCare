
using System.ComponentModel.DataAnnotations;
using VetCare.Entities.Enums;

namespace VetCare.WebUI.ViewModels
{
    public class AppointmentViewModel
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Lütfen hasta seçiniz.")]
        [Display(Name = "Hasta")]
        public int PetId { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Lütfen veteriner hekim seçiniz.")]
        [Display(Name = "Veteriner Hekim")]
        public int VeterinarianId { get; set; }

        [Required(ErrorMessage = "Randevu tarihi zorunludur.")]
        [Display(Name = "Randevu Tarihi ve Saati")]
        public DateTime AppointmentDate { get; set; }
            = DateTime.Today.AddDays(1).AddHours(9);

        [Range(15, 120,
            ErrorMessage = "Randevu süresi 15-120 dakika arasında olmalıdır.")]
        [Display(Name = "Randevu Süresi (Dakika)")]
        public int DurationMinutes { get; set; } = 30;

        [Required(ErrorMessage = "Randevu nedeni zorunludur.")]
        [StringLength(500)]
        [Display(Name = "Randevu Nedeni")]
        public string Reason { get; set; } = string.Empty;

        [StringLength(2000)]
        [Display(Name = "Notlar")]
        public string? Notes { get; set; }

        [Display(Name = "Randevu Durumu")]
        public AppointmentStatus Status { get; set; }
            = AppointmentStatus.Pending;

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;
    }
}
