using E.Commerce.Application.Common;
using E.Commerce.Application.DTOs.Identity;
using E.Commerce.Application.Services.Contracts;
using E.Commerce.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Infrastructure.Identity.Services
{
    public class IdentityService(UserManager<ApplicationUser> userManager) : IIdentityService
    {
        public async Task<Result<bool>> CheckPasswordAsync(string email, string password, CancellationToken ct)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user is null)
                return Result<bool>.Fail(Error.Unauthorized("User.Unauthorized", $"Email or Password invaled"));


            var result = await  userManager.CheckPasswordAsync(user, password);
            return result ?
               Result<bool>.Ok(result)
               :
               Result<bool>.Fail(Error.Unauthorized("User.Unauthorized", $"Email or Password invaled"));
        }
        public async Task<Result<IdentityUserResult>> FindUserByEmailAsync(string email, CancellationToken ct)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user is null)
                return Result<IdentityUserResult>.Fail(Error.Unauthorized("User.Not Found", $"User With Email {email} Not Found"));
            return Result<IdentityUserResult>.Ok(new IdentityUserResult(user.Id,user.DisplayName, user.Email,user.UserName));
        }

        public async Task<Result<IdentityUserResult>> CreateUserAsync(RegisterDto registerDto, CancellationToken ct)
        {
            var user = new ApplicationUser()
            {
                Email = registerDto.Email,
                PhoneNumber = registerDto.PhoneNumber,
                DisplayName = registerDto.DisplayName,
                UserName = registerDto.Username
            };
          var createResult = await  userManager.CreateAsync(user,registerDto.Password);
            if (!createResult.Succeeded)
            {
                 var errors = createResult.Errors.Select(e => new Error(e.Code , e.Description)).ToList();
                  return Result<IdentityUserResult>.Fail(errors);
            }
               
            return Result<IdentityUserResult>.Ok(new IdentityUserResult(user.Id,user.DisplayName,user.Email,user.UserName));
        }

        public async Task<Result<IReadOnlyList<string>>> GetUserRolesAsync(string email, CancellationToken ct)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user is null)
                return Result<IReadOnlyList<string>>.Fail(Error.NotFound("User.NotFound", $"User with Email {email} not found"));

            var roles= await userManager.GetRolesAsync(user);
            return Result<IReadOnlyList<string>>.Ok(roles.ToList());
        }

        public async Task<Result<AddressDto>> GetCurrentUserAddressAsync(string email, CancellationToken ct)
        {
         var user = await userManager.Users.Include(U => U.Address).Where(U => U.Email == email).FirstOrDefaultAsync(ct);
            if (user is null)
                return Result<AddressDto>.Fail(Error.Unauthorized("User.Not Found", $"User With Email {email} Not Found"));

            if (user.Address is null)
                return Result<AddressDto>.Fail(Error.Unauthorized("User.Not Found", $"User With Email {email} does not Have Address"));

            return Result<AddressDto>.Ok(new AddressDto()
                { 
                    City = user.Address.City,
                    Street = user.Address.Street,
                    County = user.Address.County,
                    FirstName= user.Address.FirstName,
                    LastName= user.Address.LastName,
                });
        }

        public async Task<Result<AddressDto>> UpdateCurrentUserAddressAsync(string email, AddressDto dto, CancellationToken ct)
        {
            var user = await userManager.Users.Include(U => U.Address).Where(U => U.Email == email).FirstOrDefaultAsync(ct);

            if (user is null)
                return Result<AddressDto>.Fail(Error.Unauthorized("User.Not Found", $"User With Email {email} Not Found"));

            if (user.Address is null)
            {
                //add address
                user.Address = new Address()
                {
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    City = dto.City,
                    County = dto.County,
                    Street = dto.Street,
                };
                
            }
            else
            {
                //update address
                user.Address.FirstName = dto.FirstName;
                user.Address.LastName = dto.LastName;
                user.Address.City = dto.City;
                user.Address.County = dto.County;
                user.Address.Street = dto.Street;
            }
          var result = await userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return Result<AddressDto>.Fail(Error.Failure("Failure", "connect update or create address"));
            return Result<AddressDto>.Ok(dto);
        }
    }
}
