using CargoTrack.Entity.Entities;
using CargoTrack.Entity.Entities.Enums;
using System.Linq.Expressions;

namespace CargoTrack.DataAccess.Repositories.Cargos
{
    // Liste filtreleri ve dashboard sayaçları aynı tanımları kullansın diye tek yerde tutulur
    public static class CargoPredicates
    {
        // Süreci bitmiş: teslim edildi veya göndericiye iade edildi
        public static readonly Expression<Func<Cargo, bool>> IsFinished =
            c => c.CargoStatus == CargoStatus.Delivered || c.CargoStatus == CargoStatus.ReturnedToSender;

        public static readonly Expression<Func<Cargo, bool>> IsActive =
            c => c.CargoStatus != CargoStatus.Delivered && c.CargoStatus != CargoStatus.ReturnedToSender;

        // Tahmini teslim tarihi geçmiş ve süreci bitmemiş
        public static Expression<Func<Cargo, bool>> IsDelayed(DateTime today) =>
            c => c.EstimatedDeliveryDate < today &&
                 c.CargoStatus != CargoStatus.Delivered &&
                 c.CargoStatus != CargoStatus.ReturnedToSender;

        // Sorunlu: geciken, teslim edilemeyen veya iade sürecindeki
        public static Expression<Func<Cargo, bool>> IsProblem(DateTime today) =>
            c => c.CargoStatus == CargoStatus.DeliveryFailed ||
                 c.CargoStatus == CargoStatus.ReturnInProgress ||
                 (c.EstimatedDeliveryDate < today &&
                  c.CargoStatus != CargoStatus.Delivered &&
                  c.CargoStatus != CargoStatus.ReturnedToSender);
    }
}
