using VetCare.Entities.Abstract;

namespace VetCare.Entities.Concrete
{
    public class Examination : BaseEntity
    {
        public int PetId { get; set; }

        public Pet Pet { get; set; } = null!;

        public int VeterinarianId { get; set; }

        public Veterinarian Veterinarian { get; set; } = null!;

        public int? AppointmentId { get; set; }

        public Appointment? Appointment { get; set; }

        public DateTime ExaminationDate { get; set; }
            = DateTime.UtcNow;

        public string Complaint { get; set; } = string.Empty;

        public string? Anamnesis { get; set; }

        public string? ClinicalFindings { get; set; }

        public string? Diagnosis { get; set; }

        public decimal? Weight { get; set; }

        public decimal? Temperature { get; set; }

        public int? HeartRate { get; set; }

        public int? RespiratoryRate { get; set; }

        public string? TreatmentPlan { get; set; }

        public decimal Fee { get; set; }

        public string? Notes { get; set; }
    }
}