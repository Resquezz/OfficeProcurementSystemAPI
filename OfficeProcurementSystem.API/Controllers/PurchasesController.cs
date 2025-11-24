using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OfficeProcurementSystem.API.Controllers
{
    /// <summary>
    /// Controller for managing purchases.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class PurchasesController : ControllerBase
    {
        private readonly IPurchaseService _purchaseService;
        public PurchasesController(IPurchaseService purchaseService)
        {
            _purchaseService = purchaseService;
        }

        /// <summary>
        /// Gets all purchases from database.
        /// </summary>
        /// <response>Returns collection of PurchaseViewModel</response>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _purchaseService.GetAllPurchasesAsync());
        }

        /// <summary>
        /// Gets purchase from database by id.
        /// </summary>
        /// <response>Returns purchase as PurchaseViewModel</response>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            return Ok(await _purchaseService.GetPurchaseByIdAsync(id));
        }

        /// <summary>
        /// Creates purchase into database.
        /// </summary>
        /// <response>Returns created purchase as PurchaseViewModel</response>
        [HttpPost]
        public async Task<IActionResult> Create(CreatePurchaseDTO request)
        {
            return Ok(await _purchaseService.CreatePurchaseAsync(request));
        }

        /// <summary>
        /// Updates purchase into database.
        /// </summary>
        /// <response>Returns updated purchase as PurchaseViewModel</response>
        [HttpPut]
        public async Task<IActionResult> Update(UpdatePurchaseDTO request)
        {
            return Ok(await _purchaseService.UpdatePurchaseAsync(request));
        }

        /// <summary>
        /// Deletes purchase from database.
        /// </summary>
        [HttpDelete]
        public async Task<IActionResult> Delete(DeletePurchaseDTO request)
        {
            await _purchaseService.DeletePurchaseAsync(request);
            return Ok();
        }
    }
}
