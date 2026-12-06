using VetCare.Entities.Abstract;

namespace VetCare.Entities.Concrete
{
    public class Treatment : BaseEntity
    {
        public int ExaminationId { get; set; }

        public Examination Examination { get; set; } = null!;

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public bool IsCompleted { get; set; }

        public decimal Fee { get; set; }

        public string? Notes { get; set; }
    }
}