using CargoTrack.DataAccess.Repositories.Cargos;
using CargoTrack.DTO.DTOs.CargoDtos;
using CargoTrack.Entity.Entities;
using Mapster;

namespace CargoTrack.Business.Services.Cargos
{
    public class CargoService(ICargoRepo _cargoRepo) : ICargoService
    {
        public async Task<CargoTrackingDto?> GetTrackingInfoAsync(string trackCode)
        {
            if (string.IsNullOrWhiteSpace(trackCode))
                return null;

            var cargo = await _cargoRepo.GetByTrackCodeWithDetailsAsync(trackCode.Trim());
            if (cargo is null)
                return null;

            var dto = cargo.Adapt<CargoTrackingDto>();
            dto.MaskedSenderName = MaskFullName(cargo.Sender);
            dto.MaskedReceiverName = MaskFullName(cargo.Receiver);

            return dto;
        }

        /// <summary>"Ayşe Yılmaz" → "Ay** Yı****"</summary>
        private static string MaskFullName(Customer? customer)
        {
            if (customer is null)
                return "-";

            return string.Join(" ", MaskWord(customer.FirstName), MaskWord(customer.LastName)).Trim();
        }

        private static string MaskWord(string? word)
        {
            if (string.IsNullOrWhiteSpace(word))
                return string.Empty;

            var visible = Math.Min(2, word.Length);
            return word[..visible] + new string('*', word.Length - visible);
        }
    }
}