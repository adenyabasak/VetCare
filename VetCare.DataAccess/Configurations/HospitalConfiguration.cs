using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetCare.Entities.Concrete;

namespace VetCare.DataAccess.Configurations
{
    public class HospitalConfiguration :
        IEntityTypeConfiguration<Species>,
        IEntityTypeConfiguration<Breed>,
        IEntityTypeConfiguration<Pet>,
        IEntityTypeConfiguration<PetOwner>,
        IEntityTypeConfiguration<Veterinarian>,
        IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Species> builder)
        {
            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasIndex(x => x.Name)
                .IsUnique();
        }

        public void Configure(EntityTypeBuilder<Breed> builder)
        {
            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasIndex(x => new { x.SpeciesId, x.Name })
                .IsUnique();
        }

        public void Configure(EntityTypeBuilder<Pet> builder)
        {
            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.MicrochipNumber)
                .HasMaxLength(50);

            builder.HasIndex(x => x.MicrochipNumber)
                .IsUnique();

            builder.Property(x => x.Weight)
                .HasPrecision(8, 3);
        }

        public void Configure(EntityTypeBuilder<PetOwner> builder)
        {
            builder.Property(x => x.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.LastName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.PhoneNumber)
                .IsRequired()
                .HasMaxLength(30);

            builder.HasOne(x => x.AppUser)
                .WithOne()
                .HasForeignKey<PetOwner>(x => x.AppUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        public void Configure(EntityTypeBuilder<Veterinarian> builder)
        {
            builder.HasOne(x => x.AppUser)
                .WithOne()
                .HasForeignKey<Veterinarian>(x => x.AppUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.Property(x => x.Reason)
                .IsRequired()
                .HasMaxLength(500);

            builder.HasIndex(x => new
            {
                x.VeterinarianId,
                x.AppointmentDate
            });
        }
    }
}