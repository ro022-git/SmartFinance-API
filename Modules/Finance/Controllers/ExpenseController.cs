using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartFinance.API.Modules.Finance.DTOs;
using SmartFinance.API.Modules.Finance.Services;

namespace SmartFinance.API.Modules.Finance.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ExpenseController : ControllerBase
    {
        private readonly IExpenseService _expenseService;

        public ExpenseController(IExpenseService expenseService)
        {
            _expenseService = expenseService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _expenseService.GetAllAsync();
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _expenseService.GetByIdAsync(id);
            return Ok(response);
        }

        [HttpGet("date-range")]
        public async Task<IActionResult> GetByDateRange([FromQuery] DateTime start, [FromQuery] DateTime end)
        {
            var response = await _expenseService.GetByDateRangeAsync(start, end);
            return Ok(response);
        }

        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            var response = await _expenseService.GetByCategoryAsync(categoryId);
            return Ok(response);
        }

        [HttpGet("loan/{loanId}")]
        public async Task<IActionResult> GetByLoan(int loanId)
        {
            var response = await _expenseService.GetByLoanAsync(loanId);
            return Ok(response);
        }

        [HttpGet("total")]
        public async Task<IActionResult> GetTotal([FromQuery] DateTime? start = null, [FromQuery] DateTime? end = null)
        {
            var response = await _expenseService.GetTotalExpenseAsync(start, end);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateExpenseDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _expenseService.CreateAsync(dto);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateExpenseDto dto)
        {
            if (id != dto.Id)
                return BadRequest("ID mismatch");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _expenseService.UpdateAsync(dto);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _expenseService.DeleteAsync(id);
            return Ok(response);
        }
    }
}
