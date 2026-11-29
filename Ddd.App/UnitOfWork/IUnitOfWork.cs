namespace Ddd.App.UnitOfWork
{
    public interface IUnitOfWork
    {
        public Task BeginAsync();
        public Task CommitAsymc();
        public Task RollbackAsync();
        public bool UseScopedTransactions { get; }
    }
}
