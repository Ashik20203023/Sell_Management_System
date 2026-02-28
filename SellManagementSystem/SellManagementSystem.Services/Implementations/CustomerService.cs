using SellManagementSystem.Entities;
using SellManagementSystem.Services.Interfaces;
using SellManagementSystem.Data.UnitOfWork;

namespace SellManagementSystem.Services.Implementations
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CustomerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Customer>> GetAllAsync()

        {
            return await _unitOfWork.Customers.GetAllAsync();
        }

        public async Task<Customer?> GetByIdAsync(int? id)
        {
            return await _unitOfWork.Customers.GetByIdAsync(id);
        }

        public async Task<Customer> CreateAsync(Customer customer)
        {
            await _unitOfWork.Customers.AddAsync(customer);
            await _unitOfWork.CompleteAsync();
            return customer;
        }

        public async Task<bool> UpdateAsync(int id, Customer customer)
        {
            var existing = await _unitOfWork.Customers.GetByIdAsync(id);
            if (existing == null) return false;

            existing.Name = customer.Name;
            existing.Email = customer.Email;
            existing.Phone = customer.Phone;

            _unitOfWork.Customers.Update(existing);
            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _unitOfWork.Customers.GetByIdAsync(id);
            if (existing == null) return false;

            _unitOfWork.Customers.Delete(existing);
            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<Customer?>GetByEmailAsync(string email)
        {
            return await _unitOfWork.Customers.GetByEmailAsync(email);
        }

        public async Task<IEnumerable<Customer>> SearchCustomerByAsync(string? phone, string? name, string? email)
        {
            return await _unitOfWork.Customers.SearchCustomerByAsync(phone, name, email);
        }

        public async Task<IEnumerable<Object>> GetCustomerOrderAsync()
        {
            return await _unitOfWork.Customers.GetCustomerOrderAsync();
        }
    }
}