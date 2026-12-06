using VetCare.Entities.Abstract;
using VetCare.Entities.Enums;

namespace VetCare.Entities.Concrete
{
    public class Pet : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public DateTime? BirthDate { get; set; }

        public Gender Gender { get; set; } = Gender.Unknown;

        public string? Color { get; set; }

        public decimal? Weight { get; set; }

        public string? MicrochipNumber { get; set; }

        public string? PassportNumber { get; set; }

        public bool IsNeutered { get; set; }

        public bool IsDeceased { get; set; }

        public string? ImageUrl { get; set; }

        public string? Allergies { get; set; }

        public string? ChronicDiseases { get; set; }

        public string? Notes { get; set; }

        public int PetOwnerId { get; set; }

        public PetOwner PetOwner { get; set; } = null!;

        public int SpeciesId { get; set; }

        public Species Species { get; set; } = null!;

        public int? BreedId { get; set; }

        public Breed? Breed { get; set; }
    }
}