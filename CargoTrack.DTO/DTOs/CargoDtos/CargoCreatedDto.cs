namespace CargoTrack.DTO.DTOs.CargoDtos
{
    // Kargo oluşturulduktan sonra kullanıcıya gösterilen özet
    public class CargoCreatedDto
    {
        public Guid Id { get; set; }
        public string TrackCode { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public DateTime EstimatedDeliveryDate { get; set; }
    }
}