using CargoTrack.Entity.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargoTrack.DataAccess.Configurations
{
    public class DeliveryConfiguration : IEntityTypeConfiguration<Delivery>
    {
        public void Configure(EntityTypeBuilder<Delivery> builder)
        {
            builder.Property(d => d.ReceivedByName).HasMaxLength(100).IsRequired();

            // Kargo başına en fazla bir teslimat (bire-bir)
            builder.HasOne(d => d.Cargo)
                   .WithOne(c => c.Delivery)
                   .HasForeignKey<Delivery>(d => d.CargoId);

            builder.HasOne(d => d.Employee)
                   .WithMany(e => e.Deliveries)
                   .HasForeignKey(d => d.EmployeeId);
        }
    }
}
