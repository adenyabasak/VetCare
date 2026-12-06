using VetCare.Entities.Abstract;

namespace VetCare.Entities.Concrete
{
    public class PrescriptionItem : BaseEntity
    {
        public int PrescriptionId { get; set; }

        public Prescription Prescription { get; set; } = null!;

        public string MedicationName { get; set; } = string.Empty;

        public string Dosage { get; set; } = string.Empty;

        public string Frequency { get; set; } = string.Empty;

        public string AdministrationRoute { get; set; }
            = string.Empty;

        public int DurationDays { get; set; }

        public string? Instructions { get; set; }
    }
}