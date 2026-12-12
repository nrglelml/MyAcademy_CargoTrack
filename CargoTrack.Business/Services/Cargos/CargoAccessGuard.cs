using CargoTrack.Business.Exceptions;
using CargoTrack.Business.Services.CurrentUsers;
using CargoTrack.Entity.Constants;
using CargoTrack.Entity.Entities;

namespace CargoTrack.Business.Services.Cargos
{
    public class CargoAccessGuard(ICurrentUserService _currentUser) : ICargoAccessGuard
    {
        public async Task EnsureCanOperateAsync(Cargo cargo)
        {
            if (_currentUser.IsInRole(RoleNames.Admin))
                return;

            if (_currentUser.IsInRole(RoleNames.Manager))
            {
                var branchId = await _currentUser.GetBranchIdAsync();
                if (branchId is not null &&
                    (cargo.OriginBranchId == branchId || cargo.DestinationBranchId == branchId))
                {
                    return;
                }
            }

            throw new ForbiddenException("Bu kargo üzerinde işlem yapma yetkiniz yok.");
        }

        public async Task<Guid> ResolveOriginBranchIdAsync(Guid requestedBranchId)
        {
            if (_currentUser.IsInRole(RoleNames.Admin))
                return requestedBranchId;

            if (_currentUser.IsInRole(RoleNames.Manager))
            {
                return await _currentUser.GetBranchIdAsync()
                       ?? throw new ForbiddenException("Hesabınız bir şubeye bağlı değil. Yöneticinizle iletişime geçin.");
            }

            throw new ForbiddenException("Kargo kabul etme yetkiniz yok.");
        }

        public Guid GetPerformingUserId()
            => _currentUser.UserId ?? throw new ForbiddenException("Bu işlem için giriş yapmalısınız.");
    }
}