namespace CargoTrack.Business.Services.CurrentUsers
{
    
    public interface ICurrentUserService
    {
        bool IsAuthenticated { get; }
        Guid? UserId { get; }
        string? UserName { get; }

        bool IsInRole(string role);

        //Personelse bağlı olduğu şube (Manager için kendi şubesi), değilse null
        Task<Guid?> GetBranchIdAsync();

        //Personel kaydının Id'si, değilse null
        Task<Guid?> GetEmployeeIdAsync();

        //Müşteri hesabıysa Customer Id'si, değilse null
        Task<Guid?> GetCustomerIdAsync();
    }
}