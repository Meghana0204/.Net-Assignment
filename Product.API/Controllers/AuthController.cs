using Microsoft.AspNetCore.Mvc;

using Product.Common.DTOs;
using Product.Common.Models;

using Product.Service.Abstraction;

using System;
using System.Threading.Tasks;

namespace Product.API.Controllers
{
    /// <summary>
    /// Handles Authentication APIs
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        /// <summary>
        /// Constructor Dependency Injection
        /// </summary>
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Login API
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Login
        (
            [FromBody] LoginRequest request
        )
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                LoginResponseDTO response =
                    await _authService.LoginAsync(request);

                if (response == null)
                {
                    return Unauthorized
                    (
                        "Invalid phone number or password"
                    );
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}