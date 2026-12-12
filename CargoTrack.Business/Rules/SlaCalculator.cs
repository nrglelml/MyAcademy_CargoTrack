using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.Business.Rules
{
    //Tahmini teslim tarihi, gecikme ve zamanında teslimat. Pazar günü teslimat yok
    public static class SlaCalculator
    {
        //Süreci tamamlanmış durumlar
        public static readonly CargoStatus[] CompletedStatuses =
            [CargoStatus.Delivered, CargoStatus.ReturnedToSender];

        public static DateTime CalculateEstimatedDeliveryDate(DateTime shipmentDate, int deliveryDays)
        {
            var date = shipmentDate.Date;
            var added = 0;

            while (added < deliveryDays)
            {
                date = date.AddDays(1);
                if (date.DayOfWeek != DayOfWeek.Sunday)
                    added++;
            }

            return date;
        }

        public static bool IsCompleted(CargoStatus status) => CompletedStatuses.Contains(status);

        //Tahmini günü geçmiş ve tamamlanmamış kargo gecikmiştir.
        public static bool IsDelayed(CargoStatus status, DateTime estimatedDeliveryDate, DateTime now)
            => !IsCompleted(status) && now.Date > estimatedDeliveryDate.Date;

        //Zamanında teslimat oldu mu sorgusu
        public static bool IsDeliveredOnTime(DateTime estimatedDeliveryDate, DateTime? deliveredDate)
            => deliveredDate.HasValue && deliveredDate.Value.Date <= estimatedDeliveryDate.Date;
    }
}