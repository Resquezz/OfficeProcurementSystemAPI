using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OfficeProcurementSystem.API.Controllers
{
    /// <summary>
    /// Controller for managing budgets.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class BudgetsController : ControllerBase
    {
        private readonly IBudgetService _budgetService;
        public BudgetsController(IBudgetService budgetService)
        {
            _budgetService = budgetService;
        }

        /// <summary>
        /// Gets all budgets from database.
        /// </summary>
        /// <response>Returns collection of budgets as BudgetViewModel</response>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _budgetService.GetAllBudgetsAsync());
        }

        /// <summary>
        /// Gets budget from database by id.
        /// </summary>
        /// <response>Returns budget as BudgetViewModel</response>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            return Ok(await _budgetService.GetBudgetByIdAsync(id));
        }

        /// <summary>
        /// Creates budget into database.
        /// </summary>
        /// <response>Returns created budget as BudgetViewModel</response>
        [HttpPost]
        public async Task<IActionResult> Create(CreateBudgetDTO request)
        {
            return Ok(await _budgetService.CreateBudgetAsync(request));
        }

        /// <summary>
        /// Updates budget into database.
        /// </summary>
        /// <response>Returns updated budget as BudgetViewModel</response>
        [HttpPut]
        public async Task<IActionResult> Update(UpdateBudgetDTO request)
        {
            return Ok(await _budgetService.UpdateBudgetAsync(request));
        }

        /// <summary>
        /// Deletes budget from database.
        /// </summary>
        [HttpDelete]
        public async Task<IActionResult> Delete(DeleteBudgetDTO request)
        {
            await _budgetService.DeleteBudgetAsync(request);
            return Ok();
        }
    }
}
