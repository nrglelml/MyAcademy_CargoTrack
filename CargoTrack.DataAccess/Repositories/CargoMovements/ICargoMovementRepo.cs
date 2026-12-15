using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;

namespace CargoTrack.DataAccess.Repositories.CargoMovements
{
    public interface ICargoMovementRepo : IRepository<CargoMovement>
    {
        Task<List<CargoMovement>> GetByCargoIdAsync(Guid cargoId); //kargonun hareket geçmişi eskiden yeniye
        Task<List<CargoMovement>> GetRecentAsync(Guid? branchId, int take); //son hareketler yeniden eskiye
    }
}
