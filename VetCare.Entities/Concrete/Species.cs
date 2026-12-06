using VetCare.Entities.Abstract;

namespace VetCare.Entities.Concrete
{
    public class Species : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public ICollection<Breed> Breeds { get; set; }
            = new List<Breed>();
    }
}