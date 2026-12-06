using VetCare.Entities.Abstract;

namespace VetCare.Entities.Concrete
{
    public class Cart : BaseEntity
    {
        public int AppUserId { get; set; }

        public AppUser AppUser { get; set; } = null!;

        public ICollection<CartItem> CartItems { get; set; }
            = new List<CartItem>();
    }
}