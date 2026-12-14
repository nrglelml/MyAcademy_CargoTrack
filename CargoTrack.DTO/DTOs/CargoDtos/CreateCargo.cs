using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.DTO.DTOs.CargoDtos
{

    // Kargo kabul formu. Takip no, fiyat, desi ve tahmini teslim tarihi formda yok, servis hesaplar.
    // Gönderici/alıcı telefonla aranır; kayıtlı değilse yeni müşteri oluşturulur.

    public class CreateCargoDto : CalculatePriceDto
    {
        public CargoType CargoType { get; set; } = CargoType.Parcel;

        // Gönderici
        public string SenderFirstName { get; set; } = string.Empty;
        public string SenderLastName { get; set; } = string.Empty;
        public string SenderPhoneNumber { get; set; } = string.Empty;
        public string? SenderEmail { get; set; }

        // Alıcı
        public string ReceiverFirstName { get; set; } = string.Empty;
        public string ReceiverLastName { get; set; } = string.Empty;
        public string ReceiverPhoneNumber { get; set; } = string.Empty;
        public string? ReceiverEmail { get; set; }
        public string ReceiverAddress { get; set; } = string.Empty;

        public string? Note { get; set; }
    }
}