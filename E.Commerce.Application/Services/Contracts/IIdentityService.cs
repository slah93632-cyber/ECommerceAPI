using E.Commerce.Application.Common;
using E.Commerce.Application.DTOs.Identity;
using Microsoft.EntityFrameworkCore.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Application.Services.Contracts
{
    public interface IIdentityService 
    {
       Task<Result<IdentityUserResult>>FindUserByEmailAsync(string email , CancellationToken ct);
       Task<Result<bool>>CheckPasswordAsync(string email,string password , CancellationToken ct);

       Task<Result<IdentityUserResult>> CreateUserAsync(RegisterDto registerDto , CancellationToken ct);

       Task<Result<IReadOnlyList<string>>> GetUserRolesAsync(string email, CancellationToken ct);

        Task<Result<AddressDto>> GetCurrentUserAddressAsync(string email, CancellationToken ct);

        Task<Result<AddressDto>> UpdateCurrentUserAddressAsync(string email,AddressDto dto, CancellationToken ct);

    }
}
   