using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;

namespace CargoTrack.DataAccess.Repositories.Cities
{
    public class CityRepo(AppDbContext context) : GenericRepository<City>(context), ICityRepo
    {

    }
}