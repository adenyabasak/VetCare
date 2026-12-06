
using System.ComponentModel.DataAnnotations;

namespace VetCare.WebUI.ViewModels
{
    public class VeterinarianViewModel
    {
        public int Id { get; set; }

        public int AppUserId { get; set; }

        [Required(ErrorMessage = "Ad zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Ad")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Soyad")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
        [Display(Name = "Telefon Numarası")]
        public string? PhoneNumber { get; set; }

        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "Şifre en az 8 karakter olmalıdır.")]
        [Display(Name = "Şifre")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Unvan zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Unvan")]
        public string Title { get; set; } = "Veteriner Hekim";

        [StringLength(150)]
        [Display(Name = "Uzmanlık Alanı")]
        public string? Specialization { get; set; }

        [StringLength(50)]
        [Display(Name = "Diploma Numarası")]
        public string? DiplomaNumber { get; set; }

        [StringLength(2000)]
        [Display(Name = "Özgeçmiş")]
        public string? Biography { get; set; }

        [Required(ErrorMessage = "İşe başlama tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "İşe Başlama Tarihi")]
        public DateTime HireDate { get; set; } = DateTime.Today;

        [Range(typeof(decimal), "0.01", "9999999",
            ParseLimitsInInvariantCulture = true,
            ConvertValueInInvariantCulture = true,
            ErrorMessage = "Geçerli bir muayene ücreti giriniz.")]
        [Display(Name = "Muayene Ücreti (TL)")]
        public decimal ExaminationFee { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;
    }
}
