using VetCare.Entities.Abstract;

namespace VetCare.Entities.Concrete
{
    public class Vaccine : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public string? Manufacturer { get; set; }

        public string? Description { get; set; }

        public int? RepeatIntervalDays { get; set; }

        public decimal Price { get; set; }
    }
}