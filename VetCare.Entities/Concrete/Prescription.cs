using VetCare.Entities.Abstract;

namespace VetCare.Entities.Concrete
{
    public class Prescription : BaseEntity
    {
        public int ExaminationId { get; set; }

        public Examination Examination { get; set; } = null!;

        public DateTime PrescriptionDate { get; set; }
            = DateTime.UtcNow;

        public string? Notes { get; set; }

        public ICollection<PrescriptionItem> PrescriptionItems
        { get; set; } = new List<PrescriptionItem>();
    }
}