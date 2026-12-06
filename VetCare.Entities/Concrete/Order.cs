using VetCare.Entities.Abstract;
using VetCare.Entities.Enums;

namespace VetCare.Entities.Concrete
{
    public class Order : BaseEntity
    {
        public string OrderNumber { get; set; } = string.Empty;

        public int AppUserId { get; set; }

        public AppUser AppUser { get; set; } = null!;

        public DateTime OrderDate { get; set; }
            = DateTime.UtcNow;

        public decimal TotalAmount { get; set; }

        public OrderStatus Status { get; set; }
            = OrderStatus.Pending;

        public string RecipientName { get; set; }
            = string.Empty;

        public string PhoneNumber { get; set; }
            = string.Empty;

        public string City { get; set; } = string.Empty;

        public string District { get; set; } = string.Empty;

        public string ShippingAddress { get; set; }
            = string.Empty;

        public string? PostalCode { get; set; }

        public string? Notes { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; }
            = new List<OrderItem>();

        public Payment? Payment { get; set; }
    }
}