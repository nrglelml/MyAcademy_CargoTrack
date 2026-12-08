using CargoTrack.DataAccess.Context;
using CargoTrack.DataAccess.Repositories.GenericRepositories;
using CargoTrack.Entity.Entities;

namespace CargoTrack.DataAccess.Repositories.Branches
{
    public class BranchRepo : GenericRepository<Branch>, IBranchRepo
    {
        public BranchRepo(AppDbContext context) : base(context)
        {
        }
    }
}
