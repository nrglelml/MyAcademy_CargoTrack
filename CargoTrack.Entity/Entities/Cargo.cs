using CargoTrack.Entity.Entities.Common;
using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.Entity.Entities
{
    public class Cargo:BaseEntity
    {
        public string TrackCode { get; set; } = string.Empty;

        public CargoStatus CargoStatus { get; set; } = CargoStatus.Created;
        public CargoType CargoType { get; set; }
        public DeliveryType DeliveryType { get; set; }
        public AdditionalService AdditionalServices { get; set; } = AdditionalService.None;

        // Ölçüler ve fiyat 
        public decimal Weight { get; set; }           // kg
        public decimal Width { get; set; }            // cm (En)
        public decimal Length { get; set; }           // cm (Boy)
        public decimal Height { get; set; }           // cm (Yükseklik)
        public decimal Desi { get; set; }             // En × Boy × Yükseklik / 3000
        public decimal ChargeableWeight { get; set; } // max(Weight, Desi)
        public decimal Price { get; set; }

        // Tarihler ve SLA
        public DateTime ShipmentDate { get; set; }
        public DateTime EstimatedDeliveryDate { get; set; }
        public DateTime? DeliveredDate { get; set; }

        // Dağıtıma çıkınca üretilir; doğrulanmadan Teslim Edildi'ye geçilemez
        public string? DeliveryCode { get; set; }
        public int FailedDeliveryAttempts { get; set; }

        // Teslimat adresi, kargo oluşturulduğu andaki haliyle saklanır
        public string ReceiverAddress { get; set; } = string.Empty;
        public string? Note { get; set; }

        // Gönderici / alıcı (Customer)
        public Guid SenderId { get; set; }
        public Guid ReceiverId { get; set; }

        // Şubeler
        public Guid OriginBranchId { get; set; }
        public Guid DestinationBranchId { get; set; }

        // Kargonun şu an bulunduğu yer (hareket kayıtlarıyla güncellenir)
        public Guid? CurrentBranchId { get; set; }
        public Guid? CurrentTransferCenterId { get; set; }

        //Navigation Properties
        public Customer Sender { get; set; } = null!;
        public Customer Receiver { get; set; } = null!;
        public Branch OriginBranch { get; set; } = null!;
        public Branch DestinationBranch { get; set; } = null!;
        public Branch? CurrentBranch { get; set; }
        public TransferCenter? CurrentTransferCenter { get; set; }
        public Delivery? Delivery { get; set; }
        public IList<CargoMovement> Movements { get; set; } = new List<CargoMovement>();
        public IList<DeliveryException> DeliveryExceptions { get; set; } = new List<DeliveryException>();

    }
}
