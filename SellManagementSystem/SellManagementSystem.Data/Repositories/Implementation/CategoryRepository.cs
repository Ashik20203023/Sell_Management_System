using Microsoft.EntityFrameworkCore;
using SellManagementSystem.Data.DB;
using SellManagementSystem.Data.Generic;
using SellManagementSystem.Data.Repositories.Interface;
using SellManagementSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SellManagementSystem.Data.Repositories.Implementation
{
    public class CategoryRepository: GenericRepository<Category>,ICategoryRepository
    {
        public CategoryRepository(AppDbContext context):base (context)
        { 
        }
        public async Task<Category?>GetWithProductsAsync(int id)
        {
            return await _context.Categories.Include(x=>x.Products).FirstOrDefaultAsync(x=>x.Id==id);
        }

        public async Task<IEnumerable<Category>>GetByNameAsync(string name)
        {
            return await _context.Categories.Where(c=>c.Name.ToLower().Contains(name.ToLower())).ToListAsync();
        }

        public async Task<IEnumerable<Object>>GetCategoryCountAsync()
        {
            return await _context.Products.GroupBy(p=>p.Category.Name)
                                          .Select(g=>new
                                           {
                                               CategoryName=g.Key,
                                               ProductCount=g.Count(),
                                              AveragePrice = g.Average(p => p.Price),
                                              TotalValue = g.Sum(p => p.Price)
                                          }).ToListAsync();
                                            
                                                                   
        }
    }
}
