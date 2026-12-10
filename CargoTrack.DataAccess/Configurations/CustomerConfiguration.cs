using CargoTrack.Entity.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargoTrack.DataAccess.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.Property(c => c.FirstName).HasMaxLength(50).IsRequired();
            builder.Property(c => c.LastName).HasMaxLength(50).IsRequired();
            builder.Property(c => c.PhoneNumber).HasMaxLength(20).IsRequired();
            builder.Property(c => c.Email).HasMaxLength(100);

            // Bir kullanıcı hesabı en fazla bir müşteri kaydına bağlanır
            builder.HasOne(c => c.AppUser)
                   .WithOne(u => u.Customer)
                   .HasForeignKey<Customer>(c => c.AppUserId);

            builder.HasIndex(c => c.PhoneNumber);
        }
    }
}
