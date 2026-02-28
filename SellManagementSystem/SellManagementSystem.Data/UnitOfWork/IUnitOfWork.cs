using SellManagementSystem.Data.Repositories.Interface;


namespace SellManagementSystem.Data.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        ICustomerRepository Customers { get; }
        ICategoryRepository Category { get; }
        Task<int> CompleteAsync();
    }
}