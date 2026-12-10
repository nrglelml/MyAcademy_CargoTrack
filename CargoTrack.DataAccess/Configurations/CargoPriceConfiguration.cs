using CargoTrack.Entity.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargoTrack.DataAccess.Configurations
{
    public class CargoPriceConfiguration : IEntityTypeConfiguration<CargoPrice>
    {
        public void Configure(EntityTypeBuilder<CargoPrice> builder)
        {
            builder.Property(p => p.BasePrice).HasPrecision(18, 2);
            builder.Property(p => p.IncludedWeight).HasPrecision(10, 2);
            builder.Property(p => p.PricePerExtraKg).HasPrecision(18, 2);

            // Mesafe tipi + teslimat tipi başına tek (silinmemiş) kural
            builder.HasIndex(p => new { p.DistanceType, p.DeliveryType })
                   .IsUnique()
                   .HasFilter("[IsDeleted] = 0");
        }
    }
}
