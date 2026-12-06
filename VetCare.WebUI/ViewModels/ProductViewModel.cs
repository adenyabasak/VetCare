
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace VetCare.WebUI.ViewModels
{
    public class ProductViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ürün adı zorunludur.")]
        [StringLength(150)]
        [Display(Name = "Ürün Adı")]
        public string Name { get; set; } = string.Empty;

        [Range(1, int.MaxValue,
            ErrorMessage = "Kategori seçiniz.")]
        [Display(Name = "Kategori")]
        public int CategoryId { get; set; }

        [StringLength(100)]
        [Display(Name = "Marka")]
        public string? Brand { get; set; }

        [StringLength(50)]
        [Display(Name = "Ürün Kodu (SKU)")]
        public string? SKU { get; set; }

        [StringLength(2000)]
        [Display(Name = "Ürün Açıklaması")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Fiyat zorunludur.")]
        [Range(typeof(decimal), "0.01", "9999999",
            ParseLimitsInInvariantCulture = true,
            ConvertValueInInvariantCulture = true,
            ErrorMessage = "Geçerli bir ürün fiyatı giriniz.")]
        [Display(Name = "Satış Fiyatı")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue,
            ErrorMessage = "Stok miktarı negatif olamaz.")]
        [Display(Name = "Stok Miktarı")]
        public int StockQuantity { get; set; }

        [Range(0, int.MaxValue,
            ErrorMessage = "Kritik stok miktarı negatif olamaz.")]
        [Display(Name = "Kritik Stok Seviyesi")]
        public int CriticalStockLevel { get; set; } = 5;

        [Display(Name = "Ürün Görseli")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Görsel Yükle")]
        public IFormFile? ImageFile { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Öne Çıkan Ürün")]
        public bool IsFeatured { get; set; }

        public IEnumerable<SelectListItem> Categories { get; set; }
            = new List<SelectListItem>();
    }
}
