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
    public class LoanController : ControllerBase
    {
        private readonly ILoanService _loanService;

        public LoanController(ILoanService loanService)
        {
            _loanService = loanService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _loanService.GetAllAsync();
            return Ok(response);
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActiveLoans()
        {
            var response = await _loanService.GetActiveLoansAsync();
            return Ok(response);
        }

        [HttpGet("overdue")]
        public async Task<IActionResult> GetOverdueLoans()
        {
            var response = await _loanService.GetOverdueLoansAsync();
            return Ok(response);
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var response = await _loanService.GetLoanSummaryAsync();
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _loanService.GetByIdAsync(id);
            return Ok(response);
        }

        [HttpGet("{id}/payments")]
        public async Task<IActionResult> GetPayments(int id)
        {
            var response = await _loanService.GetLoanPaymentsAsync(id);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateLoanDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _loanService.CreateAsync(dto);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateLoanDto dto)
        {
            if (id != dto.Id)
                return BadRequest("ID mismatch");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _loanService.UpdateAsync(dto);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _loanService.DeleteAsync(id);
            return Ok(response);
        }
    }
}