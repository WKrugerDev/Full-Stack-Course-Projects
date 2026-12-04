using Microsoft.AspNetCore.Mvc;
using UserAuthApi.Api.Services;
using UserAuthApi.Api.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace UserAuthApi.Api.Controllers
{
    /// <summary>
    /// Controller for managing authorization.
    /// Manages user authentication and authorization.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        //Register AuthService as a dependency in the controller constructor
        private readonly AuthService _authService;
        private readonly ILogger<AuthController> _logger;
        public AuthController(AuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        //POST: api/auth/register
        /// <summary>
        /// Registers a new user.
        /// </summary>
        /// <param name="dto">The registration data transfer object.</param>
        /// <returns>The result of the registration operation.</returns>
        /// <remarks>
        /// Sample request:
        ///
        ///     POST api/auth/register
        ///     {
        ///         "username": "john.doe",
        ///         "email": "john@example.com",
        ///         "name": "John",
        ///         "surname": "Doe",
        ///         "displayName": "Johnny",
        ///         "password": "Password123!"
        ///     }
        /// 
        /// /// Sample error responses:
        ///
        ///     400: [{ "code": "DuplicateEmail", "description": "Email 'john@example.com' is already taken." }]
        ///     400: [{ "code": "", "description": "Username already taken." }]
        ///     500: "An error occurred during registration."
        ///
        ///
        /// </remarks>
        /// <response code="200">Returns the result of the registration operation.</response>
        /// <response code="400">If the registration data is invalid or the username is already taken.</response>
        /// <response code="500">If an error occurs during the registration process.</response>
        [HttpPost("register")]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public async Task<IActionResult> Register([FromBody] DTOs.RegisterDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var (result, user) = await _authService.RegisterAsync(dto);
                if (result.Succeeded)
                {
                    return Ok(new AuthResponseDto
                    {
                        Message = "Registration successful. Please login to continue.",
                        UserName = user!.UserName ?? string.Empty,
                        DisplayName = user!.DisplayName ?? string.Empty
                    });
                }
                return BadRequest(result.Errors);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "An error occurred during registration.");
                return StatusCode(500, "An error occurred during registration.");
            }
        }

        //Post: api/auth/login
        /// <summary>
        /// Logs in a user.
        /// </summary>
        /// <param name="dto">The login data transfer object.</param>
        /// <returns>The result of the login operation.</returns>
        /// <remarks>
        /// Sample request:
        /// 
        ///     POST api/auth/login
        ///     {
        ///         "usernameOrEmail": "john.doe or john@example.com",
        ///         "password": "Password123!",
        ///         "rememberMe": false
        ///     }
        /// 
        /// Sample error responses:
        ///
        ///     400: { "errors": { "UsernameOrEmail": ["The UsernameOrEmail field is required."] } }
        ///     401: "Invalid login attempt."
        ///     401: "Account is locked out. Please try again later."
        ///     404: "User not found."
        ///     500: "An error occurred during login."
        ///
        ///
        /// </remarks>
        /// <response code="200">Returns the result of the login operation.</response>
        /// <response code="400">If the login data is invalid.</response>
        /// <response code="401">If the credentials are incorrect or account is locked out.</response>
        /// <response code="404">If the user is not found.</response>
        /// <response code="500">If an error occurs during the login process.</response>
        [HttpPost("login")]
        [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public async Task<IActionResult> Login([FromBody] DTOs.LoginDto dto)
        {
            try{
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var (result, user) = await _authService.LoginAsync(dto);
                if (user == null)
                    return NotFound("User not found.");

                if (result.IsLockedOut)
                    return Unauthorized("Account is locked out. Please try again later.");
                
                if (result.Succeeded)
                {
                    return Ok(new AuthResponseDto
                    {
                        Message = "Login successful.",
                        UserName = user!.UserName ?? string.Empty,
                        DisplayName = user!.DisplayName ?? string.Empty,
                        Email = user!.Email ?? string.Empty
                    });
                }

                return Unauthorized("Invalid login attempt.");
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "An error occurred during login.");
                return StatusCode(500, "An error occurred during login.");
            }
        }

        //POST: api/auth/logout
        /// <summary>
        /// Logs out the currently authenticated user.
        /// </summary>
        /// <returns>The result of the logout operation.</returns>
        /// <remarks>
        /// Sample request:
        ///     POST api/auth/logout
        /// 
        /// 
        /// 
        /// </remarks>
        /// <response code="200">Returns the result of the logout operation.</response>
        /// <response code="401">If the user is not authenticated.</response>
        /// <response code="500">If an error occurs during the logout process.</response>
        [Authorize]
        [HttpPost("logout")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Logout()
        {
            try{
                // Note: Cookie auth is cleared here. Once JWT is implemented,
                // refresh token revocation will be added to fully invalidate the session.
                await _authService.LogoutAsync();
                return Ok(new { Message = "Logout successful." });
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "An error occurred during logout.");
                return StatusCode(500, "An error occurred during logout.");
            }
        }
    }
}