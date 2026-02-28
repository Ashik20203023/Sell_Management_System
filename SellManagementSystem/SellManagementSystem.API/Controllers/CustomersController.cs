using Microsoft.AspNetCore.Mvc;
using SellManagementSystem.Entities;
using SellManagementSystem.Services.Interfaces;

namespace SellManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _service;

        public CustomersController(ICustomerService service)
        {
            _service = service;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Customer customer)
        {
            var created = await _service.CreateAsync(customer);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Customer customer)
        {
            var updated = await _service.UpdateAsync(id, customer);
            if (!updated) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }

        [HttpGet("Get By Email")]
        public async Task<IActionResult>GetByEmail(string email)
        {
            return Ok(await _service.GetByEmailAsync(email));
        }

        [HttpGet("Search")]
        public async Task<IActionResult> GetSearch(string? phone, string? name, string? email)
        {
            var result= await _service.SearchCustomerByAsync(phone, name, email);
            return Ok(result);
        }

        [HttpGet("Order-Summery")]
        public async Task<IActionResult> GetCustomerSummery()
        {
            var result= await _service.GetCustomerOrderAsync();
            return Ok(result);
        }
    }
}