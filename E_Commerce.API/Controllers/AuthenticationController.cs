using E.Commerce.Application.DTOs.Identity;
using E.Commerce.Application.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController(IAuthenticationService authenticationService) : ApiBaseController
    {
        //Login
        [HttpPost("login")]
        public async Task<ActionResult<UserDto>> Login(LoginDto loginDto, CancellationToken ct = default)
        {
            var result = await authenticationService.LoginAsync(loginDto, ct);
            return ToActionResult(result);
        }

        //Register
        [HttpPost("register")]
        public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto, CancellationToken ct = default)
        {

            var result = await authenticationService.RegisterAsync(registerDto, ct);
            return ToActionResult(result);
        }

        //check email exist
        [HttpGet("emailExist/{email}")]
        public async Task<ActionResult<bool>>CheckEmail(string email, CancellationToken ct = default)
        {
            var rasulr = await authenticationService.CheckEmailExistAsync(email, ct);
            return ToActionResult(rasulr);
        }


        //Get current user
        [HttpGet("currentUser")]
        [Authorize]
        public async Task<ActionResult<UserDto>> GetCurrentUser(CancellationToken ct = default)
        {
            var email = User.FindFirstValue(ClaimTypes.Email) ?? throw new UnauthorizedAccessException();
            var result = await authenticationService.GetCurrentUserAsync(email, ct);
            return ToActionResult(result);
        }



        //Get current user Address
        [HttpGet("Address")]
        [Authorize]
        public async Task<ActionResult<AddressDto>> GetCurrentUserAddress(CancellationToken ct = default)
        {
            var email = User.FindFirstValue(ClaimTypes.Email) ?? throw new UnauthorizedAccessException();
            var result = await authenticationService.GetCurrentUserAddressAsync(email, ct);
            return ToActionResult(result);
        }

        //Update current user Address
        [HttpPut("Address")]
        [Authorize]
        public async Task<ActionResult<AddressDto>>UpdateCurrentUserAddress(AddressDto dto, CancellationToken ct = default)
        {
            var email = User.FindFirstValue(ClaimTypes.Email) ?? throw new UnauthorizedAccessException();
            var result = await authenticationService.UpdateCurrentUserAddressAsync(email,dto, ct);
            return ToActionResult(result);
        }

    }
}
