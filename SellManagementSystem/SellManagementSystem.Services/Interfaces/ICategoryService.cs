using SellManagementSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SellManagementSystem.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int? id);
        Task<Category> CreateAsync(Category category);
        Task<bool> UpdateAsync(int id, Category category);
        Task<bool> DeleteAsync(int id);
        Task<Category?> GetWithProductsAsync(int id);

        Task<IEnumerable<Category>>GetByNameAsync(string name);

        Task<IEnumerable<Object>> GetCategoryCountAsync();
    }
}
