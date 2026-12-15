using CargoTrack.Business.Rules;
using CargoTrack.DTO.DTOs.CargoDtos;
using CargoTrack.DTO.DTOs.CustomerDtos;
using CargoTrack.DTO.DTOs.DashboardDtos;
using CargoTrack.DTO.DTOs.EmployeeDtos;
using CargoTrack.Entity.Entities;
using Mapster;

namespace CargoTrack.Business.Mappings
{
    public static class MapsterConfig
    {
        public static void RegisterMappings()
        {
            // Personel listesi
            TypeAdapterConfig<Employee, ResultEmployeeDto>.NewConfig()
                .Map(dest => dest.FullName, src => src.AppUser.FirstName + " " + src.AppUser.LastName)
                .Map(dest => dest.UserName, src => src.AppUser.UserName)
                .Map(dest => dest.Email, src => src.AppUser.Email)
                .Map(dest => dest.WorkplaceName,
                     src => src.Branch != null ? src.Branch.Name + " (" + src.Branch.City.Name + ")"
                          : src.TransferCenter != null ? src.TransferCenter.Name + " (" + src.TransferCenter.City.Name + ")"
                          : "-");

            TypeAdapterConfig<Customer, ResultCustomerDto>.NewConfig()
                .Map(dest => dest.HasAccount, src => src.AppUserId != null);
            // Hareket → giriş yapmış kullanıcılar için
            TypeAdapterConfig<CargoMovement, CargoMovementDto>.NewConfig()
                .Map(dest => dest.LocationName, src => LocationOf(src))
                .Map(dest => dest.PerformedByName,
                     src => src.PerformedByUser != null
                         ? src.PerformedByUser.FirstName + " " + src.PerformedByUser.LastName
                         : string.Empty);

            // Hareket kaydı → dashboard'daki son hareketler (takip no ile)
            TypeAdapterConfig<CargoMovement, RecentMovementDto>.NewConfig()
                .Map(dest => dest.TrackCode, src => src.Cargo != null ? src.Cargo.TrackCode : string.Empty)
                .Map(dest => dest.LocationName, src => LocationOf(src))
                .Map(dest => dest.PerformedByName,
                     src => src.PerformedByUser != null
                         ? src.PerformedByUser.FirstName + " " + src.PerformedByUser.LastName
                         : string.Empty);
            // Hareket → herkese açık zaman çizelgesi (kişi bilgisi yok)
            TypeAdapterConfig<CargoMovement, CargoTimelineItemDto>.NewConfig()
                .Map(dest => dest.Status, src => src.ToStatus)
                .Map(dest => dest.Date, src => src.MovementDate)
                .Map(dest => dest.LocationName, src => LocationOf(src));

            TypeAdapterConfig<DeliveryException, DeliveryExceptionDto>.NewConfig()
                .Map(dest => dest.EmployeeName,
                     src => src.Employee != null && src.Employee.AppUser != null
                         ? src.Employee.AppUser.FirstName + " " + src.Employee.AppUser.LastName
                         : string.Empty);

            // Herkese açık takip ekranı
            TypeAdapterConfig<Cargo, CargoTrackingDto>.NewConfig()
                .Map(dest => dest.OriginBranchName, src => src.OriginBranch.Name)
                .Map(dest => dest.OriginBranchCityName, src => src.OriginBranch.City.Name)
                .Map(dest => dest.DestinationBranchName, src => src.DestinationBranch.Name)
                .Map(dest => dest.DestinationBranchCityName, src => src.DestinationBranch.City.Name)
                .Map(dest => dest.IsDelayed, src => SlaCalculator.IsDelayed(src.CargoStatus, src.EstimatedDeliveryDate, DateTime.Now))
                .Map(dest => dest.Timeline, src => src.Movements.OrderByDescending(m => m.MovementDate))
                .Ignore(dest => dest.MaskedSenderName)    // serviste maskelenerek doldurulur
                .Ignore(dest => dest.MaskedReceiverName);

            // Liste satırı
            TypeAdapterConfig<Cargo, ResultCargoDto>.NewConfig()
                .Map(dest => dest.SenderFullName, src => src.Sender.FirstName + " " + src.Sender.LastName)
                .Map(dest => dest.ReceiverFullName, src => src.Receiver.FirstName + " " + src.Receiver.LastName)
                .Map(dest => dest.OriginBranchName, src => src.OriginBranch.Name)
                .Map(dest => dest.DestinationBranchName, src => src.DestinationBranch.Name)
                .Map(dest => dest.IsDelayed, src => SlaCalculator.IsDelayed(src.CargoStatus, src.EstimatedDeliveryDate, DateTime.Now));

            // Detay ekranı
            TypeAdapterConfig<Cargo, CargoDetailDto>.NewConfig()
                .Map(dest => dest.SenderFullName, src => src.Sender.FirstName + " " + src.Sender.LastName)
                .Map(dest => dest.SenderPhoneNumber, src => src.Sender.PhoneNumber)
                .Map(dest => dest.ReceiverFullName, src => src.Receiver.FirstName + " " + src.Receiver.LastName)
                .Map(dest => dest.ReceiverPhoneNumber, src => src.Receiver.PhoneNumber)
                .Map(dest => dest.OriginBranchName, src => src.OriginBranch.Name)
                .Map(dest => dest.OriginCityName, src => src.OriginBranch.City.Name)
                .Map(dest => dest.DestinationBranchName, src => src.DestinationBranch.Name)
                .Map(dest => dest.DestinationCityName, src => src.DestinationBranch.City.Name)
                .Map(dest => dest.CurrentLocationName,
                     src => src.CurrentTransferCenter != null ? src.CurrentTransferCenter.Name
                          : src.CurrentBranch != null ? src.CurrentBranch.Name
                          : "-")
                .Map(dest => dest.IsDelayed, src => SlaCalculator.IsDelayed(src.CargoStatus, src.EstimatedDeliveryDate, DateTime.Now))
                .Map(dest => dest.ReceivedByName, src => src.Delivery != null ? src.Delivery.ReceivedByName : null)
                .Map(dest => dest.DeliveredByName,
                     src => src.Delivery != null && src.Delivery.Employee != null && src.Delivery.Employee.AppUser != null
                         ? src.Delivery.Employee.AppUser.FirstName + " " + src.Delivery.Employee.AppUser.LastName
                         : null)
                .Map(dest => dest.Movements, src => src.Movements.OrderByDescending(m => m.MovementDate))
                .Map(dest => dest.DeliveryExceptions, src => src.DeliveryExceptions.OrderBy(d => d.AttemptNumber)).Ignore(dest => dest.DeliveryCode);
        }

        private static string LocationOf(CargoMovement movement)
            => movement.TransferCenter != null ? movement.TransferCenter.Name
             : movement.Branch != null ? movement.Branch.Name
             : "-";
    }
}

