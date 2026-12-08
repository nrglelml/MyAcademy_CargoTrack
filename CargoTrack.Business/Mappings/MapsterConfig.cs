using CargoTrack.DTO.DTOs.CargoDtos;
using CargoTrack.Entity.Entities;
using Mapster;

namespace CargoTrack.Business.Mappings
{
    public static class MapsterConfig
    {
        public static void RegisterMappings()
        {
            TypeAdapterConfig<Cargo, CargoTrackingDto>.NewConfig()
                .Map(dest => dest.OriginBranchName, src => src.OriginBranch.Name)
                .Map(dest => dest.OriginBranchCityName, src => src.OriginBranch.City.Name)
                .Map(dest => dest.DestinationBranchName, src => src.DestinationBranch.Name)
                .Map(dest => dest.DestinationBranchCityName, src => src.DestinationBranch.City.Name)
                .Ignore(dest => dest.MaskedSenderName)
                .Ignore(dest => dest.MaskedReceiverName);
        }
    }
}
