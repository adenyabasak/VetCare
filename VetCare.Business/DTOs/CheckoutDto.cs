
using System.ComponentModel.DataAnnotations;

namespace VetCare.Business.DTOs
{
    public class CheckoutDto
    {
        [Required(ErrorMessage = "Ad soyad zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Ad Soyad")]
        public string RecipientName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
        [StringLength(20)]
        [Display(Name = "Telefon Numarası")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "İl zorunludur.")]
        [StringLength(100)]
        [Display(Name = "İl")]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "İlçe zorunludur.")]
        [StringLength(100)]
        [Display(Name = "İlçe")]
        public string District { get; set; } = string.Empty;

        [Required(ErrorMessage = "Teslimat adresi zorunludur.")]
        [StringLength(500)]
        [Display(Name = "Teslimat Adresi")]
        public string ShippingAddress { get; set; } = string.Empty;

        [StringLength(10)]
        [Display(Name = "Posta Kodu")]
        public string? PostalCode { get; set; }

        [StringLength(500)]
        [Display(Name = "Sipariş Notu")]
        public string? Notes { get; set; }
    }
}
