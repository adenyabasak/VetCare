using VetCare.Entities.Abstract;

namespace VetCare.Entities.Concrete
{
    public class Veterinarian : BaseEntity
    {
        public int AppUserId { get; set; }

        public AppUser AppUser { get; set; } = null!;

        public string Title { get; set; } = string.Empty;

        public string? Specialization { get; set; }

        public string? DiplomaNumber { get; set; }

        public string? Biography { get; set; }

        public DateTime HireDate { get; set; }

        public decimal ExaminationFee { get; set; }
    }
}