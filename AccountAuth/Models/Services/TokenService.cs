using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using AccountAuth.Configurations;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.CodeAnalysis.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AccountAuth.Models.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;
        private readonly AppDbContext _context;
        private UserManager<IdentityUser> _userManager;
        private readonly TokenValidationParameters _validationParameters;

        public TokenService(IConfiguration configuration,
                            AppDbContext context,
                            UserManager<IdentityUser> userManager,
                            TokenValidationParameters validationParameters)
        {
            _context = context;
            _configuration = configuration;
            _userManager = userManager;
            _validationParameters = validationParameters;
        }


        public async Task<string> GenerateJwtToken(IdentityUser user)
        {
            // Collect Cliams from user 
            var UserClaims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            var userRoles = await _userManager.GetRolesAsync(user);

            foreach (var role in userRoles)
            {
                UserClaims.Add(new Claim(ClaimTypes.Role, role));
            }

            // Descripe and prepare the jwt token
            var JwtSecurityToken = new JwtSecurityToken(
                expires: DateTime.UtcNow.Add(TimeSpan.Parse(_configuration["JwtConfig:ExpirationTime"])),
                claims: UserClaims,
                issuer: _configuration["JwtConfig:Issuer"],
                audience: _configuration["JwtConfig:Audience"],
                signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtConfig:Secret"])), SecurityAlgorithms.HmacSha256)
            );

            var jwtHandler = new JwtSecurityTokenHandler();

            var jwtToken = jwtHandler.WriteToken(JwtSecurityToken);

            return jwtToken;
        }

        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }

        public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
        {
            _validationParameters.ValidateLifetime = false;
            _validationParameters.ValidateIssuer = true;
            _validationParameters.ValidateAudience = true;
            _validationParameters.ValidIssuer = _configuration["JwtConfig:Issuer"];
            _validationParameters.ValidAudience = _configuration["JwtConfig:Audience"];
            _validationParameters.ValidateIssuerSigningKey = true;
            _validationParameters.IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtConfig:Secret"]));


            var JwtSecurityTokenHandelr = new JwtSecurityTokenHandler();

            try
            {
                ClaimsPrincipal principal = JwtSecurityTokenHandelr.ValidateToken(token, _validationParameters, out var ValidatedToken);

                JwtSecurityToken jwtSecurityToken = ValidatedToken as JwtSecurityToken;

                if (jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
                {
                    return null;
                }

                return principal;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool IsExpiredJwtToken(ClaimsPrincipal principal)
        {
            if (principal == null)
                return false;

            var ExpirationTimeClaim = principal.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Exp);

            if (ExpirationTimeClaim == null)
                return false;

            var UnixDatTime = long.Parse(ExpirationTimeClaim.Value);

            var ExpiryTime = UnixTimeToDateTime(UnixDatTime);

            return ExpiryTime < DateTime.UtcNow;
        }

        public bool VerifyRefreshToken(RefreshToken refreshToken)
        {
            if (refreshToken is null)
                return false;

            if (refreshToken.IsUsed || refreshToken.IsRevoked)
                return false;


            if (refreshToken.ExpirationTime < DateTime.UtcNow)
                return false;

            return true;
        }


        public async Task<bool> StoreRefreshToken(RefreshToken refreshToken)
        {
            if (refreshToken == null)
                return false;

            var IsVerified = VerifyRefreshToken(refreshToken);

            if (IsVerified)
            {
                await _context.RefreshTokens.AddAsync(refreshToken);
                await _context.SaveChangesAsync();

                return true;
            }
            return false;
        } 

        public DateTime UnixTimeToDateTime(long unixTime)
        {
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            dateTime = dateTime.AddSeconds(unixTime);

            return dateTime;
        }
    }
}