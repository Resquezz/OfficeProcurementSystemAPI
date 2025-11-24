using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OfficeProcurementSystem.API.Controllers
{
    /// <summary>
    /// Controller for managing categories.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        /// <summary>
        /// Gets all categories from database.
        /// </summary>
        /// <response>Returns collection of categories as CategoryViewModel</response>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _categoryService.GetAllCategoriesAsync());
        }

        /// <summary>
        /// Gets category from database by id.
        /// </summary>
        /// <response>Returns category as CategoryViewModel</response>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            return Ok(await _categoryService.GetCategoryByIdAsync(id));
        }

        /// <summary>
        /// Creates category into database.
        /// </summary>
        /// <response>Returns created category as CategoryViewModel</response>
        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryDTO request)
        {
            return Ok(await _categoryService.CreateCategoryAsync(request));
        }

        /// <summary>
        /// Updates category into database.
        /// </summary>
        /// <response>Returns updated category as CategoryViewModel</response>
        [HttpPut]
        public async Task<IActionResult> Update(UpdateCategoryDTO request)
        {
            return Ok(await _categoryService.UpdateCategoryAsync(request));
        }

        /// <summary>
        /// Deletes category from database.
        /// </summary>
        [HttpDelete]
        public async Task<IActionResult> Delete(DeleteCategoryDTO request)
        {
            await _categoryService.DeleteCategoryAsync(request);
            return Ok();
        }
    }
}
