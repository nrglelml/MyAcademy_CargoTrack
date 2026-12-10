using CargoTrack.Entity.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargoTrack.DataAccess.Configurations
{
    public class AddressConfiguration : IEntityTypeConfiguration<Address>
    {
        public void Configure(EntityTypeBuilder<Address> builder)
        {
            builder.Property(a => a.Title).HasMaxLength(50).IsRequired();
            builder.Property(a => a.District).HasMaxLength(50).IsRequired();
            builder.Property(a => a.FullAddress).HasMaxLength(500).IsRequired();

            builder.HasOne(a => a.Customer)
                   .WithMany(c => c.Addresses)
                   .HasForeignKey(a => a.CustomerId);

            builder.HasOne(a => a.City)
                   .WithMany()
                   .HasForeignKey(a => a.CityId);
        }
    }
}
