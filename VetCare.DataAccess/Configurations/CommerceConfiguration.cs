using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetCare.Entities.Concrete;

namespace VetCare.DataAccess.Configurations
{
    public class CommerceConfiguration :
        IEntityTypeConfiguration<Category>,
        IEntityTypeConfiguration<Product>,
        IEntityTypeConfiguration<Cart>,
        IEntityTypeConfiguration<CartItem>,
        IEntityTypeConfiguration<Order>,
        IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasIndex(x => x.Name)
                .IsUnique();
        }

        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Brand)
                .HasMaxLength(100);

            builder.Property(x => x.SKU)
                .HasMaxLength(50);

            builder.HasIndex(x => x.SKU)
                .IsUnique();

            builder.Property(x => x.Price)
                .HasPrecision(18, 2);
        }

        public void Configure(EntityTypeBuilder<Cart> builder)
        {
            builder.HasOne(x => x.AppUser)
                .WithOne()
                .HasForeignKey<Cart>(x => x.AppUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        public void Configure(EntityTypeBuilder<CartItem> builder)
        {
            builder.HasIndex(x => new
            {
                x.CartId,
                x.ProductId
            }).IsUnique();
        }

        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.Property(x => x.OrderNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(x => x.OrderNumber)
                .IsUnique();
        }

        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.HasOne(x => x.Order)
                .WithOne(x => x.Payment)
                .HasForeignKey<Payment>(x => x.OrderId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}