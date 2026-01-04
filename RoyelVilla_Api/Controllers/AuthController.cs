using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RoyelVilla_Api.Data;
using RoyelVilla_Api.Models;
using RoyelVilla_Api.Models.DTO;
using RoyelVilla_Api.Services;

namespace RoyelVilla_Api.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VillaDTO>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<object>>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<UserDTO>>> Register(RegistrationRequestDTO registrationRequestDTO)
        {
            try
            {
                if (registrationRequestDTO == null)
                {
                    return BadRequest(ApiResponse<UserDTO>.BadRequest("Registration data is required."));
                }

                if (await _authService.IsEmailExists(registrationRequestDTO.Email))
                {
                    return Conflict(ApiResponse<UserDTO>.Conflict("User with this email already exists."));
                }

                var user = await _authService.RegisterAsync(registrationRequestDTO);

                if (user == null)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, ApiResponse<UserDTO>.InternalServerError("User registration failed."));
                }

                var response = ApiResponse<UserDTO>.Created(user, "User registered successfully.");
                return CreatedAtAction(nameof(Register), response);
            }
            catch (Exception)
            {
                var errorResponse = ApiResponse<UserDTO>.InternalServerError("An unexpected error occurred during registration.");
                return StatusCode(StatusCodes.Status500InternalServerError, errorResponse);
            }
            
        }
    }
}
