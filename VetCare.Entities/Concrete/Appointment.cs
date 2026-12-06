using VetCare.Entities.Abstract;
using VetCare.Entities.Enums;

namespace VetCare.Entities.Concrete
{
    public class Appointment : BaseEntity
    {
        public int PetId { get; set; }

        public Pet Pet { get; set; } = null!;

        public int VeterinarianId { get; set; }

        public Veterinarian Veterinarian { get; set; } = null!;

        public DateTime AppointmentDate { get; set; }

        public int DurationMinutes { get; set; } = 30;

        public string Reason { get; set; } = string.Empty;

        public string? Notes { get; set; }

        public AppointmentStatus Status { get; set; }
            = AppointmentStatus.Pending;
    }
}