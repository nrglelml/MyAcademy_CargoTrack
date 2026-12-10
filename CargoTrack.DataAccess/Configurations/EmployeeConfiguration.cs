using CargoTrack.Entity.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargoTrack.DataAccess.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            // Bir kullanıcı hesabı en fazla bir personel kaydına bağlanır
            builder.HasOne(e => e.AppUser)
                   .WithOne(u => u.Employee)
                   .HasForeignKey<Employee>(e => e.AppUserId);

            builder.HasOne(e => e.Branch)
                   .WithMany(b => b.Employees)
                   .HasForeignKey(e => e.BranchId);

            builder.HasOne(e => e.TransferCenter)
                   .WithMany(t => t.Employees)
                   .HasForeignKey(e => e.TransferCenterId);

            // Personel ya bir şubeye ya da bir transfer merkezine bağlıdır, ikisine birden değil
            builder.ToTable(t => t.HasCheckConstraint(
                "CK_Employee_SingleWorkplace",
                "([BranchId] IS NULL AND [TransferCenterId] IS NOT NULL) OR ([BranchId] IS NOT NULL AND [TransferCenterId] IS NULL)"));
        }
    }
}
