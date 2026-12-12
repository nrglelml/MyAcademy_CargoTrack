using CargoTrack.Entity.Entities;
using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.Business.Rules
{
    public static class DistanceResolver
    {
        public static DistanceType Resolve(City origin, City destination)
        {
            if (origin.Id == destination.Id)
                return DistanceType.SameCity;

            if (origin.Region == destination.Region)
                return DistanceType.SameRegion;

            return DistanceType.DifferentRegion;
        }
    }
}