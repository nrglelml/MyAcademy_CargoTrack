using CargoTrack.Entity.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargoTrack.DataAccess.Configurations
{
    public class AdditionalServicePriceConfiguration : IEntityTypeConfiguration<AdditionalServicePrice>
    {
        public void Configure(EntityTypeBuilder<AdditionalServicePrice> builder)
        {
            builder.Property(p => p.Price).HasPrecision(18, 2);

            builder.HasIndex(p => p.Service)
                   .IsUnique()
                   .HasFilter("[IsDeleted] = 0");
        }
    }
}
