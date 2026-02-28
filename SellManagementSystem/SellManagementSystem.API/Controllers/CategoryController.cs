using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SellManagementSystem.Entities;
using SellManagementSystem.Services.Interfaces;

namespace SellManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet("Get All")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _categoryService.GetAllAsync());
        }
        [HttpGet("Get By Id")]
        public async Task<IActionResult>GetById(int id )
        {
            var result = await _categoryService.GetByIdAsync(id);
            if(result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost("Category Post")]
        public async Task<IActionResult> Create(Category category)
        {
            var result= await _categoryService.CreateAsync(category);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult>Update(int id, Category category)
        {
            var result=await _categoryService.UpdateAsync(id, category);
            if(!result) return NotFound();
            return Ok(result);

        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result= await _categoryService.DeleteAsync(id);
            if (!result) return NotFound();
            return Ok(result);
        }

        [HttpGet("id/with products")]
        public async Task<IActionResult> GetByProduct(int id)
        {
            return Ok(await _categoryService.GetWithProductsAsync(id));
        }

        [HttpGet("By Name")]
        public async Task<IActionResult>GetByName(string name)
        {
            return Ok(await _categoryService.GetByNameAsync(name));
        }

        [HttpGet("Category Count ")]
        public async Task<IActionResult>GetcategoryCount()
        {
            return Ok(await _categoryService.GetCategoryCountAsync());
        }
    }
}
