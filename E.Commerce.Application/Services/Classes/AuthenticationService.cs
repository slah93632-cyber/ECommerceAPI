using E.Commerce.Application.Common;
using E.Commerce.Application.DTOs.Identity;
using E.Commerce.Application.Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Application.Services.Classes
{
    public class AuthenticationService(IIdentityService identityService , ITokenService tokenService) : IAuthenticationService
    {
        public async Task<Result<bool>> CheckEmailExistAsync(string email, CancellationToken ct = default)
        {
          var result = await  identityService.FindUserByEmailAsync(email, ct);
            if (result.IsSuccess)
                return Result<bool>.Ok(true);
            return Result<bool>.Fail(result.Errors);


        }

        public async Task<Result<AddressDto>> GetCurrentUserAddressAsync(string email, CancellationToken ct = default)
        {
          return await  identityService.GetCurrentUserAddressAsync(email, ct);

        }

        public async Task<Result<UserDto>> GetCurrentUserAsync(string email, CancellationToken ct = default)
        {

            var useResult = await identityService.FindUserByEmailAsync(email, ct);
            if (useResult.IsSuccess)
            {
                var user = useResult.Data;
                var roles = await identityService.GetUserRolesAsync(user.Email,ct);

                var token = await tokenService.CreateTokenAsync(user.Id,user.Email,user.UserName,roles.Data);
                return Result<UserDto>.Ok(
                    new UserDto()
                    {
                       DisplayName = useResult.Data.DisplayName,
                       Email = useResult.Data.Email, 
                       Token = token                       
                    });                    
            }
            else
            {
                return Result<UserDto>.Fail(useResult.Errors);
            }

        }

        public async Task<Result<UserDto>> LoginAsync(LoginDto loginDto, CancellationToken ct = default)
        {
            //Check email
           var userResult = await identityService.FindUserByEmailAsync(loginDto.Email, ct);
            if (!userResult.IsSuccess)
                return Result<UserDto>.Fail(userResult.Errors);
            //Check password
            var passwordResult = await identityService.CheckPasswordAsync(loginDto.Email,loginDto.Password, ct);
            if (!passwordResult.IsSuccess)
                return Result<UserDto>.Fail(passwordResult.Errors);
            //return UserDto
            var roleresult = await identityService.GetUserRolesAsync(userResult.Data.Email, ct);
            var token = await tokenService.CreateTokenAsync(userResult.Data.Id, userResult.Data.Email, userResult.Data.UserName, roleresult.Data);


            var user = userResult.Data;

            return Result<UserDto>.Ok(new UserDto()
            {
                Email = user.Email,
                Token = token,
                DisplayName = user.DisplayName
            });

        }

        public async Task<Result<UserDto>> RegisterAsync(RegisterDto registerDto, CancellationToken ct = default)
        {
            //create user
           var createReasult = await identityService.CreateUserAsync(registerDto, ct);
            if(!createReasult.IsSuccess)
                return Result<UserDto>.Fail(createReasult.Errors);

            var roleresult = await identityService.GetUserRolesAsync(createReasult.Data.Email, ct);
            var token = await tokenService.CreateTokenAsync(createReasult.Data.Id, createReasult.Data.Email, createReasult.Data.UserName, roleresult.Data);


            var user = createReasult.Data;
            return Result<UserDto>.Ok(new UserDto()
            {
                DisplayName = user.DisplayName,
                Email = user.Email,
                Token = token
            });

        }

        public async Task<Result<AddressDto>> UpdateCurrentUserAddressAsync(string email, AddressDto dto, CancellationToken ct = default)
        {
           return await identityService.UpdateCurrentUserAddressAsync(email, dto, ct);
        }
    }
}
