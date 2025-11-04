using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using AccountAuth.Configurations;
using AccountAuth.Models;
using AccountAuth.Models.DTOs;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AccountAuth.Models.Services;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Linq.Expressions;
using Azure.Core;
using RestSharp;
using RestSharp.Authenticators;
using System.Text.Encodings.Web;

namespace AccountAuth.Controllers
{
    [Route("api/{controller}")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly JwtConfig _jwtConfig;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly TokenValidationParameters _tokenValidationParameters;
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ITokenService _tokenService;

        public AuthController(IOptions<JwtConfig> jwtConfig,
                            UserManager<IdentityUser> userManager,
                            TokenValidationParameters tokenValidationParameters,
                            AppDbContext context,
                            ITokenService tokenService,
                            IConfiguration configuration)
        {
            _jwtConfig = jwtConfig.Value;
            _userManager = userManager;
            _tokenValidationParameters = tokenValidationParameters;
            _context = context;
            _tokenService = tokenService;
            _configuration = configuration;
        }


        [HttpGet("ConfirmEmail/{userId}")]
        public IActionResult ConfirmEmail([FromRoute] string userId, [FromQuery] string code)
        {
            if (userId == null || code == null)
                return BadRequest(new AuthResult()
                {
                    Result = false,
                    Errors = new List<string>() { "Invalid Parameters" }
                });

            return Ok();
        }

        private async Task<RestResponse> SendAnEmail(string to, string subject, string body)
        {
            var clientOptions = new RestClientOptions(@"https://api.mailgun.net")
            {
                Authenticator = new HttpBasicAuthenticator("api", _configuration["MailGunConfig:APi_Key"])
            };

            var client = new RestClient(clientOptions);

            var request = new RestRequest("/v3/sandbox288750792e8341a6820bbf8409ec9e9d.mailgun.org/messages", Method.Post);

            request.AlwaysMultipartFormData = true;
            request.AddParameter("to", to);
            request.AddParameter("subject", subject);
            request.AddParameter("from", "Account Auth <postmaster@sandbox288750792e8341a6820bbf8409ec9e9d.mailgun.org>");
            request.AddParameter("text", body);

            var response = await client.ExecuteAsync(request);

            return response;
        }

        [HttpPost("Register")] // api/auth/Register
        public async Task<IActionResult> Register([FromBody] UserRegisterDTO userRegisterDTO)
        {
            if (ModelState.IsValid)
            {

                // check email if exist in db

                var userExist = await _userManager.FindByEmailAsync(userRegisterDTO.Email);

                if (userExist is not null)
                {
                    return BadRequest(new AuthResult()
                    {
                        Result = false,
                        Errors = new List<string>() { "Email already exist" }
                    });
                }

                // create credentials

                var user = new IdentityUser()
                {
                    UserName = userRegisterDTO.Name,
                    Email = userRegisterDTO.Email,
                    EmailConfirmed = false
                };

                var result = await _userManager.CreateAsync(user, userRegisterDTO.Password);

                if (result.Succeeded)
                {
                    // verify and confirm the email

                    var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);

                    var emailBody = $"Please confirm the email here <a href=#URL#>Click Here</a>";

                    var emailSubject = "Confirm your email";

                    // https://localhost:5000/Auth/ConfirmEmail?userId=&code=
                    var callBackUrl = Request.Scheme + "://" + Request.Host + Url.Action(action: "ConfirmEmail", controller: "Auth", new {userId = user.Id, code = code});

                    emailBody = emailBody.Replace("#URL#", UrlEncoder.Default.Encode(callBackUrl));

                    // Send Email

                    var response  = await SendAnEmail(user.Email, emailSubject, emailBody);

                    if (!response.IsSuccessful)
                    {
                        return Ok(new AuthResult()
                        {
                            Result = false,
                            Errors = new List<string>(){ "Please Confirm your email again later", $"{response.ErrorMessage}, {response.ErrorException.Message}" }
                        });
                    }
                       

                    // Create Token
                    var jwtToken = await _tokenService.GenerateJwtToken(user);

                    var refreshToken = new RefreshToken()
                    {
                        Token = _tokenService.GenerateRefreshToken(),
                        UserId = user.Id,
                        AddedAt = DateTime.UtcNow,
                        ExpirationTime = DateTime.UtcNow.AddDays(7),
                        IsRevoked = false,
                        IsUsed = false,
                    };

                    var IsStord = await _tokenService.StoreRefreshToken(refreshToken);

                    if (IsStord)
                    {
                        return Ok(new AuthResult()
                        {
                            Result = true,
                            Token = jwtToken,
                            RefreshToken = refreshToken.Token,
                        });
                    } 
                }
                else
                {
                    return BadRequest(new AuthResult()
                    {
                        Result = false,
                        Errors = new List<string>() { "Invalid Credentials Format" }
                    });
                }

            }
            return BadRequest(new AuthResult()
            {
                Errors = new List<string>() { "Invalid payload" },
                Result = false
            });
        }


        private async Task<string> CreateAnotherJwtToken(IdentityUser user)
        {
            var JwtSecurityTokenHandler = new JwtSecurityTokenHandler();


            var UserClaims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(JwtRegisteredClaimNames.Iat, DateTime.Now.ToUniversalTime().ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            var userRoles = await _userManager.GetRolesAsync(user);

            foreach (var role in userRoles)
            {
                UserClaims.Add(new Claim(ClaimTypes.Role, role));
            }

            var tokenDescriptor = new SecurityTokenDescriptor()
            {
                Subject = new ClaimsIdentity(UserClaims),
                Expires = DateTime.Now.AddHours(1),
                Issuer = _jwtConfig.Issuer,
                Audience = _jwtConfig.Audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtConfig.Secret)),
                                                            SecurityAlgorithms.HmacSha256)
            };

            //var token = JwtSecurityToken.WriteToken(new JwtSecurityToken()); // takes JwtSecurityToken 
            var token = JwtSecurityTokenHandler.CreateToken(tokenDescriptor); // takes SecurityTokenDescriptor
            return JwtSecurityTokenHandler.WriteToken(token);
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDTO userLoginDTO)
        {
            if (ModelState.IsValid)
            {
                // checking if the user exist

                var userExist = await _userManager.FindByEmailAsync(userLoginDTO.Email);

                if (userExist is null)
                    return BadRequest(new AuthResult()
                    {
                        Errors = new List<string>() { "Invalid payload" },
                        Result = false
                    });

                // Checking the password

                var isCorrect = await _userManager.CheckPasswordAsync(userExist, userLoginDTO.Password);

                if (!isCorrect)
                    return BadRequest(new AuthResult()
                    {
                        Errors = new List<string>() { "Invalid Credentials" },
                        Result = false
                    });

                // create a token

                var jwtToken = await _tokenService.GenerateJwtToken(userExist);

                RefreshToken refreshToken = new RefreshToken()
                {
                    Token = _tokenService.GenerateRefreshToken(),
                    UserId = userExist.Id,
                    AddedAt = DateTime.UtcNow,
                    ExpirationTime = DateTime.UtcNow.AddDays(7),
                    IsUsed = false,
                    IsRevoked = false,
                };


                var IsStored = await _tokenService.StoreRefreshToken(refreshToken);

                if (IsStored)
                    return Ok(new AuthResult()
                    {
                        Result = true,
                        Token = jwtToken,
                        RefreshToken = refreshToken.Token
                    });
            }
            return BadRequest(new AuthResult()
            {
                Errors = new List<string>() { "Invalid payload" },
                Result = false
            });
        }


        [HttpGet]
        [Authorize()]
        public IActionResult Test()
        {
            return Ok(new { Message = "Done" });
        }

        [HttpPost("RefreshToken")]
        public async Task<IActionResult> RefreshToken([FromBody] TokenRequetDTO tokenRequetDTO)
        {
            if (ModelState.IsValid)
            {
                var principal = _tokenService.GetPrincipalFromExpiredToken(tokenRequetDTO.AccessToken);

                if (principal == null)
                    return BadRequest(new AuthResult()
                    {
                        Result = false,
                        Errors = new List<string>() { "Invalid Tokens" }
                    });

                var IsExpiredJwtToken = _tokenService.IsExpiredJwtToken(principal);

                if (!IsExpiredJwtToken)
                    return BadRequest(new AuthResult()
                    {
                        Result = false,
                        Errors = new List<string>() { "Access Token is not expired yet" }
                    });


                var userId = principal.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier).Value;

                var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == userId);

                if (user == null || userId == null)
                    return BadRequest(new AuthResult()
                    {
                        Result = false,
                        Errors = new List<string>()
                        {
                            "Server Error"
                        }
                    });

                var jwtToken = await _tokenService.GenerateJwtToken(user);

                // checking refresh token

                var refreshTokenDB = await _context.RefreshTokens.FirstOrDefaultAsync(x => x.Token == tokenRequetDTO.RefreshToken && x.UserId == userId);

                if (refreshTokenDB == null)
                    return BadRequest(new AuthResult()
                    {
                        Result = false,
                        Errors = new List<string>() { "Invalid Tokens" }
                    });

                var IsVerified = _tokenService.VerifyRefreshToken(refreshTokenDB);

                if (!IsVerified)
                    return BadRequest(new AuthResult()
                    {
                        Result = false,
                        Errors = new List<string>() { "Invalid Tokens." }
                    });

                refreshTokenDB.IsUsed = true;
                refreshTokenDB.IsRevoked = true;

                var newRefreshToken = new RefreshToken()
                {
                    Token = _tokenService.GenerateRefreshToken(),
                    AddedAt = DateTime.UtcNow,
                    ExpirationTime = DateTime.UtcNow.AddDays(7),
                    UserId = userId,
                    IsRevoked = false,
                    IsUsed = false
                };

                var IsStored = await _tokenService.StoreRefreshToken(newRefreshToken);

                if (IsStored)
                {
                    return Ok(new AuthResult()
                    {
                        Result = true,
                        Token = jwtToken,
                        RefreshToken = newRefreshToken.Token
                    });
                }

                return BadRequest(new AuthResult()
                {
                    Result = false,
                    Errors = new List<string> { "Server Error" }
                });
            }
            return BadRequest(new AuthResult()
            {
                Errors = new List<string>() { "Invalid Parameters" },
                Result = false
            });
        }
    }
}

/*

var JwtSecurityTokenHandler = new JwtSecurityTokenHandler();

            _tokenValidationParameters.ValidateLifetime = false; // for test

            if (tokenRequetDTO.AccessToken is null || tokenRequetDTO.RefreshToken is null)
                return null;

            try
            {
                var claimsPrinciple = JwtSecurityTokenHandler.ValidateToken(tokenRequetDTO.AccessToken, _tokenValidationParameters, out var validateToken);

                // check the encodding algorithm

                if (validateToken is JwtSecurityToken jwtSecurityToken)
                {
                    bool result = jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.OrdinalIgnoreCase);

                    if (result == false)
                        return null;
                }

                // check the expiry time

                var ExpirationTimeClaim = claimsPrinciple.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Exp);

                long ExpirationTimeInUnix = long.Parse(ExpirationTimeClaim.Value);

                var expiryDate = UnixTimeToDateTime(ExpirationTimeInUnix);

                if (expiryDate >= DateTime.UtcNow)
                    return new AuthResult()
                    {
                        Result = "False",
                        Errors = new List<string>() { "Not Expired Tokens" }
                    };



                // checking refresh token

                var refreshToken = _context.RefreshTokens.FirstOrDefault(x => x.Token == tokenRequetDTO.RefreshToken);

                if (refreshToken is null)
                    return new AuthResult()
                    {
                        Result = "False",
                        Errors = new List<string>() { "Invalid Tokens" }
                    };

                if (refreshToken.IsUsed)
                    return new AuthResult()
                    {
                        Result = "False",
                        Errors = new List<string>() { "Invalid Tokens" }
                    };

                if (refreshToken.IsRevoked)
                    return new AuthResult()
                    {
                        Result = "False",
                        Errors = new List<string>() { "Invalid Tokens" }
                    };

                if (refreshToken.ExpirationTime < DateTime.UtcNow)
                    return new AuthResult()
                    {
                        Result = "False",
                        Errors = new List<string>() { "Invalid Tokens" }
                    };


                refreshToken.IsUsed = true;

                _context.RefreshTokens.Update(refreshToken);
                await _context.SaveChangesAsync();

                var userdb = _context.Users.FirstOrDefault(x => x.Id == refreshToken.UserId);

                return await GenerateJwtToken(userdb);

            }
            catch (Exception ex)
            {
                return new AuthResult()
                {
                    Result = "False",
                    Errors = new List<string>() { "Server Error" }
                };
            }


*/