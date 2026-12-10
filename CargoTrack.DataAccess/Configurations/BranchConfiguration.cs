using CargoTrack.Entity.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargoTrack.DataAccess.Configurations
{
    public class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.Property(b => b.Name).HasMaxLength(100).IsRequired();
            builder.Property(b => b.Address).HasMaxLength(500);
            builder.Property(b => b.PhoneNumber).HasMaxLength(20);

            builder.HasOne(b => b.City)
                   .WithMany(c => c.Branches)
                   .HasForeignKey(b => b.CityId);
        }
    }
}
