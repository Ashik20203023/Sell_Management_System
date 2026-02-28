using Microsoft.EntityFrameworkCore;
using SellManagementSystem.Data.DB;
using SellManagementSystem.Data.Generic;
using SellManagementSystem.Data.Repositories.Interface;

using SellManagementSystem.Entities;

namespace SellManagementSystem.Data.Repositories.Implementations
{
    public class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
    {
        public CustomerRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Customer?> GetByEmailAsync(string email)
        {
            return await _context.Customers.FirstOrDefaultAsync(c => c.Email == email);
            
        }

        public async Task<IEnumerable<Customer>> SearchCustomerByAsync(string? phone, string? name, string? email)
        {
            var query= _context.Customers.AsQueryable();
            if(!string.IsNullOrWhiteSpace(phone) )
            {
                query=query.Where(c=>c.Phone==phone);
            }
            if(!string.IsNullOrWhiteSpace(name) )
            {
                query = query.Where(c => c.Name == name);
            }
            if(!string.IsNullOrEmpty(email) )
            {
                query=query.Where(c=>c.Email==email);
            }

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<Object>>GetCustomerOrderAsync()
        {
            return await _context.Orders.GroupBy(x=>x.CustomerId)
                                  .Select(g=>new
                                  {
                                      CustomerId = g.Key,
                                      TotalOrders=g.Count(),
                                      TotalSpent=g.Sum(x=>x.TotalAmount)

                                  }).ToListAsync();
                                                       
                                   
        }

        
    }
}