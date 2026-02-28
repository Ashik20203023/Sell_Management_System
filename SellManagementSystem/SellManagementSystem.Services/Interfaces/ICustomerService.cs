using SellManagementSystem.Entities;

namespace SellManagementSystem.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<IEnumerable<Customer>> GetAllAsync();
        Task<Customer?> GetByIdAsync(int? id);
        Task<Customer> CreateAsync(Customer customer);
        Task<bool> UpdateAsync(int id, Customer customer);
        Task<bool> DeleteAsync(int id);
        Task<Customer?>GetByEmailAsync(string email);
        Task<IEnumerable<Customer>> SearchCustomerByAsync(string? phone, string? name, string? email);
        Task<IEnumerable<Object>> GetCustomerOrderAsync();
    }
}