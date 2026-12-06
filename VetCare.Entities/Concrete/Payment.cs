using VetCare.Entities.Abstract;
using VetCare.Entities.Enums;

namespace VetCare.Entities.Concrete
{
    public class Payment : BaseEntity
    {
        public int OrderId { get; set; }

        public Order Order { get; set; } = null!;

        public decimal Amount { get; set; }

        public PaymentMethod Method { get; set; }
            = PaymentMethod.CreditCard;

        public PaymentStatus Status { get; set; }
            = PaymentStatus.Pending;

        public DateTime? PaymentDate { get; set; }

        public string? TransactionId { get; set; }
    }
}