using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace AccountAuth.Models.Services
{
    public interface ITokenService
    {
        Task<string> GenerateJwtToken(IdentityUser user);

        string GenerateRefreshToken();

        Task<bool> StoreRefreshToken(RefreshToken refreshToken);

        ClaimsPrincipal GetPrincipalFromExpiredToken(string token);

        bool IsExpiredJwtToken(ClaimsPrincipal principal);

        bool VerifyRefreshToken(RefreshToken refreshToken);

    }
}