using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OfficeProcurementSystem.API.Controllers
{
    /// <summary>
    /// Controller for managing suppliers.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class SuppliersController : ControllerBase
    {
        private readonly ISupplierService _supplierService;
        public SuppliersController(ISupplierService userService)
        {
            _supplierService = userService;
        }

        /// <summary>
        /// Gets all suppliers from database.
        /// </summary>
        /// <response>Returns all suppliers as SupplierViewModel</response>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _supplierService.GetAllSuppliersAsync());
        }

        /// <summary>
        /// Gets supplier from database by id.
        /// </summary>
        /// <response>Returns supplier as SupplierViewModel</response>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            return Ok(await _supplierService.GetSupplierByIdAsync(id));
        }

        /// <summary>
        /// Creates supplier into database.
        /// </summary>
        /// <response>Returns created supplier as SupplierViewModel</response>
        [HttpPost]
        public async Task<IActionResult> Create(CreateSupplierDTO request)
        {
            return Ok(await _supplierService.CreateSupplierAsync(request));
        }

        /// <summary>
        /// Updates supplier into database.
        /// </summary>
        /// <response>Returns updated supplier as SupplierViewModel</response>
        [HttpPut]
        public async Task<IActionResult> Update(UpdateSupplierDTO request)
        {
            return Ok(await _supplierService.UpdateSupplierAsync(request));
        }

        /// <summary>
        /// Deletes supplier from database.
        /// </summary>
        [HttpDelete]
        public async Task<IActionResult> Delete(DeleteSupplierDTO request)
        {
            await _supplierService.DeleteSupplierAsync(request);
            return Ok();
        }
    }
}
