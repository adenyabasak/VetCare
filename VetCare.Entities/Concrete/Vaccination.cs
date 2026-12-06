using VetCare.Entities.Abstract;

namespace VetCare.Entities.Concrete
{
    public class Vaccination : BaseEntity
    {
        public int PetId { get; set; }

        public Pet Pet { get; set; } = null!;

        public int VaccineId { get; set; }

        public Vaccine Vaccine { get; set; } = null!;

        public int VeterinarianId { get; set; }

        public Veterinarian Veterinarian { get; set; } = null!;

        public DateTime VaccinationDate { get; set; }
            = DateTime.UtcNow;

        public DateTime? NextVaccinationDate { get; set; }

        public string? BatchNumber { get; set; }

        public DateTime? ExpirationDate { get; set; }

        public decimal Fee { get; set; }

        public string? Notes { get; set; }
    }
}