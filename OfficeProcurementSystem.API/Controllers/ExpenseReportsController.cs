using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OfficeProcurementSystem.API.Controllers
{
    /// <summary>
    /// Controller for managing expense reports.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class ExpenseReportsController : ControllerBase
    {
        private readonly IExpenseReportService _expenseReportService;
        public ExpenseReportsController(IExpenseReportService expenseReportService)
        {
            _expenseReportService = expenseReportService;
        }

        /// <summary>
        /// Gets all purchase expense reports from database.
        /// </summary>
        /// <response>Returns collection of ExpenseReportViewModel</response>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _expenseReportService.GetAllReportsAsync());
        }

        /// <summary>
        /// Gets purchase expense report from database by id.
        /// </summary>
        /// <response>Returns purchase expense report as ExpenseReportViewModel</response>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            return Ok(await _expenseReportService.GetReportByIdAsync(id));
        }

        /// <summary>
        /// Creates purchase expense report into database.
        /// </summary>
        /// <response>Returns created purchase expense report as ExpenseReportViewModel</response>
        [HttpPost]
        public async Task<IActionResult> Create(CreateReportDTO request)
        {
            return Ok(await _expenseReportService.CreateReportAsync(request));
        }

        /// <summary>
        /// Updates purchase expense report into database.
        /// </summary>
        /// <response>Returns updated purchase expense report as ExpenseReportViewModel</response>
        [HttpPut]
        public async Task<IActionResult> Update(UpdateReportDTO request)
        {
            return Ok(await _expenseReportService.UpdateReportAsync(request));
        }

        /// <summary>
        /// Deletes purchase expense report from database.
        /// </summary>
        [HttpDelete]
        public async Task<IActionResult> Delete(DeleteReportDTO request)
        {
            await _expenseReportService.DeleteReportAsync(request);
            return Ok();
        }
    }
}
