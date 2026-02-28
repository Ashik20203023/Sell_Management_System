using SellManagementSystem.Data.Generic;
using SellManagementSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SellManagementSystem.Data.Repositories.Interface
{
    public interface ICategoryRepository:IGenericRepository<Category>
    {
        Task<Category?> GetWithProductsAsync(int id);

        Task<IEnumerable<Category>>GetByNameAsync(string name);

        Task<IEnumerable<Object>> GetCategoryCountAsync();
    }
}
