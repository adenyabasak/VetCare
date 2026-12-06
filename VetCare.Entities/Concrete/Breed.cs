using VetCare.Entities.Abstract;

namespace VetCare.Entities.Concrete
{
    public class Breed : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public int SpeciesId { get; set; }

        public Species Species { get; set; } = null!;

        public ICollection<Pet> Pets { get; set; }
            = new List<Pet>();
    }
}