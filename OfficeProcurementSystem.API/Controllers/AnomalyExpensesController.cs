using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OfficeProcurementSystem.API.Controllers
{
    /// <summary>
    /// Controller for managing anomaly expenses.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AnomalyExpensesController : ControllerBase
    {
        private readonly IAnomalyExpenseService _anomalyExpenseService;
        public AnomalyExpensesController(IAnomalyExpenseService anomalyExpenseService)
        {
            _anomalyExpenseService = anomalyExpenseService;
        }

        /// <summary>
        /// Gets all anomaly expenses from database.
        /// </summary>
        /// <response>Returns collection of anomaly expenses as AnomalyExpenseViewModel</response>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _anomalyExpenseService.GetAllAnomalyExpensesAsync());
        }

        /// <summary>
        /// Gets anomaly expense from database by id.
        /// </summary>
        /// <response>Returns anomaly expense as AnomalyExpenseViewModel</response>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            return Ok(await _anomalyExpenseService.GetAnomalyExpenseByIdAsync(id));
        }

        /// <summary>
        /// Creates anomaly expense into database.
        /// </summary>
        /// <response>Returns created anomaly expense as AnomalyExpenseViewModel</response>
        [HttpPost]
        public async Task<IActionResult> Create(CreateAnomalyExpenseDTO request)
        {
            return Ok(await _anomalyExpenseService.CreateAnomalyExpenseAsync(request));
        }

        /// <summary>
        /// Updates anomaly expense into database.
        /// </summary>
        /// <response>Returns updated anomaly expense as AnomalyExpenseViewModel</response>
        [HttpPut]
        public async Task<IActionResult> Update(UpdateAnomalyExpenseDTO request)
        {
            return Ok(await _anomalyExpenseService.UpdateAnomalyExpenseAsync(request));
        }

        /// <summary>
        /// Deletes anomaly expense from database.
        /// </summary>
        [HttpDelete]
        public async Task<IActionResult> Delete(DeleteAnomalyExpenseDTO request)
        {
            await _anomalyExpenseService.DeleteAnomalyExpenseAsync(request);
            return Ok();
        }
    }
}
