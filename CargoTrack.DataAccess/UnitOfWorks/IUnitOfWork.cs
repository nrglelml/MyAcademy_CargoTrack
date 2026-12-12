namespace CargoTrack.DataAccess.UnitOfWorks
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        // Hata olursa tüm değişiklikler geri alınır.
        Task ExecuteInTransactionAsync(Func<Task> action);
    }
}