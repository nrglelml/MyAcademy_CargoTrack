using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;

namespace CargoTrack.DataAccess.Repositories.AuditLogs
{
    public class AuditLogRepo(AppDbContext context) : GenericRepository<AuditLog>(context), IAuditLogRepo
    {
        // Audit kayıtları değiştirilemez ve silinemez
        public override void Update(AuditLog entity)
            => throw new InvalidOperationException("Audit log kayıtları güncellenemez.");

        public override void Remove(AuditLog entity)
            => throw new InvalidOperationException("Audit log kayıtları silinemez.");
    }
}
