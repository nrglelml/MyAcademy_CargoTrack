namespace CargoTrack.DTO.DTOs.CargoDtos
{
    // Kurye alıcıdan teslimat kodunu alır ve teslim alan kişinin adını girer
    public class DeliverCargoDto
    {
        public Guid CargoId { get; set; }
        public string DeliveryCode { get; set; } = string.Empty;
        public string ReceivedByName { get; set; } = string.Empty;
    }
}