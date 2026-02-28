using SellManagementSystem.Entities;
using SellManagementSystem.Data.Generic;

namespace SellManagementSystem.Data.Repositories.Interface
{
    public interface ICustomerRepository : IGenericRepository<Customer>
    {
        Task<Customer?> GetByEmailAsync(string email);
        Task<IEnumerable<Customer>>SearchCustomerByAsync(string? phone,string? name,string? email);
        Task<IEnumerable<Object>> GetCustomerOrderAsync();
        
    }
}