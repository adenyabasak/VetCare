
using System.ComponentModel.DataAnnotations;
using VetCare.Entities.Enums;

namespace VetCare.WebUI.ViewModels
{
    public class PetViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hasta adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Hasta Adı")]
        public string Name { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Doğum Tarihi")]
        public DateTime? BirthDate { get; set; }

        [Display(Name = "Cinsiyet")]
        public Gender Gender { get; set; } = Gender.Unknown;

        [StringLength(100)]
        [Display(Name = "Renk")]
        public string? Color { get; set; }

        [Range(typeof(decimal), "0.01", "9999",
            ParseLimitsInInvariantCulture = true,
            ConvertValueInInvariantCulture = true,
            ErrorMessage = "Geçerli bir ağırlık giriniz.")]
        [Display(Name = "Ağırlık (kg)")]
        public decimal? Weight { get; set; }

        [StringLength(50)]
        [Display(Name = "Mikroçip Numarası")]
        public string? MicrochipNumber { get; set; }

        [StringLength(50)]
        [Display(Name = "Pasaport Numarası")]
        public string? PassportNumber { get; set; }

        [Display(Name = "Kısırlaştırılmış")]
        public bool IsNeutered { get; set; }

        [Display(Name = "Vefat Etti")]
        public bool IsDeceased { get; set; }

        [StringLength(1000)]
        [Display(Name = "Alerjiler")]
        public string? Allergies { get; set; }

        [StringLength(1000)]
        [Display(Name = "Kronik Hastalıklar")]
        public string? ChronicDiseases { get; set; }

        [StringLength(1000)]
        [Display(Name = "Notlar")]
        public string? Notes { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Hasta sahibi seçiniz.")]
        [Display(Name = "Hasta Sahibi")]
        public int PetOwnerId { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Hayvan türü seçiniz.")]
        [Display(Name = "Tür")]
        public int SpeciesId { get; set; }

        [Display(Name = "Irk")]
        public int? BreedId { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;
    }
}
