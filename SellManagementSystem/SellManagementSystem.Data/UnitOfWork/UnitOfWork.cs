using SellManagementSystem.Data.DB;
using SellManagementSystem.Data.Repositories.Implementation;
using SellManagementSystem.Data.Repositories.Implementations;
using SellManagementSystem.Data.Repositories.Interface;


namespace SellManagementSystem.Data.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public ICustomerRepository Customers { get; }
        public ICategoryRepository Category { get; }
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Customers = new CustomerRepository(context);
            Category=new CategoryRepository(context);
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}