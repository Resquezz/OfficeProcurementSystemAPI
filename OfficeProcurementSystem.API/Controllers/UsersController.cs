using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OfficeProcurementSystem.API.Controllers
{
    /// <summary>
    /// Controller for managing users.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Gets all users from database.
        /// </summary>
        /// <response>Returns collection of UserViewModel</response>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _userService.GetAllUsersAsync());
        }

        /// <summary>
        /// Get user from database by its id.
        /// </summary>
        /// <response>Returns user as UserViewModel</response>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            return Ok(await _userService.GetUserByIdAsync(id));
        }

        /// <summary>
        /// Creates user into database.
        /// </summary>
        /// <response>Returns created user as UserViewModel</response>
        [HttpPost]
        public async Task<IActionResult> Create(CreateUserDTO request)
        {
            return Ok(await _userService.CreateUserAsync(request));
        }

        /// <summary>
        /// Updates user into database.
        /// </summary>
        /// <response>Returns updated user as UserViewModel</response>
        [HttpPut]
        public async Task<IActionResult> Update(UpdateUserDTO request)
        {
            return Ok(await _userService.UpdateUserAsync(request));
        }

        /// <summary>
        /// Deletes user from database.
        /// </summary>
        [HttpDelete]
        public async Task<IActionResult> Delete(DeleteUserDTO request)
        {
            await _userService.DeleteUserAsync(request);
            return Ok();
        }
    }
}
