using E.Commerce.Application.Services.Contracts;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace E.Commerce.Infrastructure
{
    public class TokenService : ITokenService
    {
        public async Task<string> CreateTokenAsync(string userId, string email, string userName, IReadOnlyList<string> roles)
        {
            //Header [type , algo]
            //Pyload [Claims]
            //Signature [secret key]

            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.GivenName, userName),
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var secretkey = "MYSEKRETKEYFOrMyAppliCationMYSEKRETKEYFOrMyAppliCationMYSEKRETKEYFOrMyAppliCationMYSEKRETKEYFOrMyAppliCation";
            var SecurtyKey =new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretkey));
            var jwtToken = new JwtSecurityToken(
                issuer: "https://localhost:7103",
                audience: "MyOnlineStore",
                claims: claims,
                expires: DateTime.UtcNow.AddDays(2),
                signingCredentials: new SigningCredentials(SecurtyKey,SecurityAlgorithms.HmacSha256Signature) 
                );
            return new JwtSecurityTokenHandler().WriteToken(jwtToken);
            
        }
    }
}
