using VetCare.Entities.Abstract;

namespace VetCare.Entities.Concrete
{
    public class PetOwner : BaseEntity
    {
        public int? AppUserId { get; set; }

        public AppUser? AppUser { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? City { get; set; }

        public string? District { get; set; }

        public string? Address { get; set; }

        public string? Notes { get; set; }

        public ICollection<Pet> Pets { get; set; }
            = new List<Pet>();
    }
}