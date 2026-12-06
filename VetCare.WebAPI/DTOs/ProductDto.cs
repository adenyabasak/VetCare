
using System.ComponentModel.DataAnnotations;

namespace VetCare.WebAPI.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ürün adı zorunludur.")]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Brand { get; set; }

        [StringLength(50)]
        public string? SKU { get; set; }

        [Range(typeof(decimal), "0.01", "9999999",
            ParseLimitsInInvariantCulture = true,
            ConvertValueInInvariantCulture = true,
            ErrorMessage = "Geçerli bir fiyat giriniz.")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue,
            ErrorMessage = "Stok miktarı negatif olamaz.")]
        public int StockQuantity { get; set; }

        [Range(0, int.MaxValue,
            ErrorMessage = "Kritik stok miktarı negatif olamaz.")]
        public int CriticalStockLevel { get; set; } = 5;

        public string? ImageUrl { get; set; }

        public bool IsFeatured { get; set; }

        public bool IsActive { get; set; } = true;

        [Range(1, int.MaxValue,
            ErrorMessage = "Geçerli bir kategori seçiniz.")]
        public int CategoryId { get; set; }
    }
}
