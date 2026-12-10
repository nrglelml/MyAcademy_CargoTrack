using CargoTrack.Entity.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargoTrack.DataAccess.Configurations
{
    public class CargoConfiguration : IEntityTypeConfiguration<Cargo>
    {
        public void Configure(EntityTypeBuilder<Cargo> builder)
        {
            builder.Property(c => c.TrackCode).HasMaxLength(20).IsRequired();
            builder.HasIndex(c => c.TrackCode).IsUnique();

            builder.Property(c => c.DeliveryCode).HasMaxLength(6);
            builder.Property(c => c.ReceiverAddress).HasMaxLength(500).IsRequired();
            builder.Property(c => c.Note).HasMaxLength(500);

            builder.Property(c => c.Weight).HasPrecision(10, 2);
            builder.Property(c => c.Width).HasPrecision(10, 2);
            builder.Property(c => c.Length).HasPrecision(10, 2);
            builder.Property(c => c.Height).HasPrecision(10, 2);
            builder.Property(c => c.Desi).HasPrecision(10, 2);
            builder.Property(c => c.ChargeableWeight).HasPrecision(10, 2);
            builder.Property(c => c.Price).HasPrecision(18, 2);

            // Dashboard ve listelerde sık filtrelenen alanlar
            builder.HasIndex(c => c.CargoStatus);
            builder.HasIndex(c => c.EstimatedDeliveryDate);

            builder.HasOne(c => c.Sender).WithMany(m => m.SentCargos).HasForeignKey(c => c.SenderId);
            builder.HasOne(c => c.Receiver).WithMany(m => m.ReceivedCargos).HasForeignKey(c => c.ReceiverId);

            builder.HasOne(c => c.OriginBranch).WithMany(b => b.OriginCargos).HasForeignKey(c => c.OriginBranchId);
            builder.HasOne(c => c.DestinationBranch).WithMany(b => b.DestinationCargos).HasForeignKey(c => c.DestinationBranchId);

            builder.HasOne(c => c.CurrentBranch).WithMany().HasForeignKey(c => c.CurrentBranchId);
            builder.HasOne(c => c.CurrentTransferCenter).WithMany().HasForeignKey(c => c.CurrentTransferCenterId);
        }
    }
}
