using E.Commerce.Application.Common;
using E.Commerce.Application.DTOs.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Application.Services.Contracts
{
    public interface IAuthenticationService
    {
        //Login
        //Email + Password ---->(Token , Email , DisplayName)
        Task<Result<UserDto>> LoginAsync(LoginDto loginDto, CancellationToken ct = default);

        //Register
        //  //Email + Password + UseName + PhoneNumber  ---->(Token , Email , DisplayName)
        Task<Result<UserDto>> RegisterAsync(RegisterDto registerDto, CancellationToken ct = default);

        //check email
        Task<Result<bool>> CheckEmailExistAsync(string email, CancellationToken ct = default);

        //Get current user
        Task<Result<UserDto>> GetCurrentUserAsync(string email, CancellationToken ct = default);

        //Get current user Address
        Task<Result<AddressDto>>GetCurrentUserAddressAsync(string email, CancellationToken ct = default);

        //Update current user Address
        Task<Result<AddressDto>> UpdateCurrentUserAddressAsync(string email,AddressDto dto, CancellationToken ct = default);

    }
}
