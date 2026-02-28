using SellManagementSystem.Data.Repositories.Interface;
using SellManagementSystem.Data.UnitOfWork;
using SellManagementSystem.Entities;
using SellManagementSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SellManagementSystem.Services.Implementations
{
    public class CategoryService:ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        public CategoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _unitOfWork.Category.GetAllAsync();
        }

        public async Task<Category?>GetByIdAsync(int? id)
        {
            return await _unitOfWork.Category.GetByIdAsync(id);
        }

        public async Task<Category>CreateAsync(Category category)
        {
            await _unitOfWork.Category.AddAsync(category);
            await _unitOfWork.CompleteAsync();
            return category;
        }

        public async Task<bool> UpdateAsync(int id,Category category)
        {
            var existing = await _unitOfWork.Category.GetByIdAsync(id);
            if (existing == null) return false;
            existing.Name = category.Name;
            _unitOfWork.Category.Update(existing);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<bool>DeleteAsync(int id)
        {
            var existing= await _unitOfWork.Category.GetByIdAsync(id);
            if(existing == null) return false;

            _unitOfWork.Category.Delete(existing);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<Category?> GetWithProductsAsync(int id)
        {
            return await _unitOfWork.Category.GetWithProductsAsync(id);
        }

        public async Task<IEnumerable<Category>>GetByNameAsync(string name)
        {
            return await _unitOfWork.Category.GetByNameAsync(name);
        }

        public async Task<IEnumerable<Object>>GetCategoryCountAsync()
        {
            return await _unitOfWork.Category.GetCategoryCountAsync();
        }
    }
}
