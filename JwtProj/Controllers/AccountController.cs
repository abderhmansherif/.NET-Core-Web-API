using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using JwtProj.DTOs;
using JwtProj.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace JwtProj.Controllers
{

    [Route("api/{controller}")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountController(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [HttpPost("Signin")]
        public async Task<IActionResult> Signin(SignInDTO signInDTO)
        {

            if (!ModelState.IsValid)
                return BadRequest(new { ModelState, signInDTO });

            var user = await _userManager.FindByEmailAsync(signInDTO.Email);

            if (user != null)
            {
                ModelState.AddModelError("Username", "this user is already registered");
                return BadRequest(new { ModelState, signInDTO});;
            }

            var appUser = new AppUser()
            {
                UserName = signInDTO.Username,
                Email = signInDTO.Email,
            };

            var results = await _userManager.CreateAsync(appUser, signInDTO.Password);

            if (!results.Succeeded)
            {
                foreach (var error in results.Errors)
                {
                    ModelState.AddModelError("Password", error.Description);
                }
                return BadRequest(new { ModelState, signInDTO});
            }

            return Ok();
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDTO loginDTO)
        {
            if (ModelState.IsValid)
            {
                var appUser = await _userManager.FindByNameAsync(loginDTO.Username);

                if (appUser is not null)
                {
                    var IsFound = await _userManager.CheckPasswordAsync(appUser, loginDTO.Password);

                    if (IsFound)
                    {
                        // Generate Token
                        
                        var claims = new List<Claim>()
                        {
                            new Claim(ClaimTypes.NameIdentifier, appUser.Id),
                            new Claim(ClaimTypes.Name, appUser.UserName),
                            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                        };

                        var roles = await _userManager.GetRolesAsync(appUser);

                        foreach (var role in roles)
                        {
                            claims.Add(new Claim(ClaimTypes.Role, role));
                        }

                        var SecurityKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes("abderhmansherifhebashiahmedmohammedrashwaan1234567889"));

                        var SigningCred = new SigningCredentials(SecurityKey, SecurityAlgorithms.HmacSha256);



                        JwtSecurityToken token = new JwtSecurityToken(
                            issuer : "http://localhost:5062" ,
                            audience : "http://localhost:5400",
                            expires : DateTime.Now.AddHours(1),
                            signingCredentials : SigningCred,
                            claims : claims
                        );


                        return Ok(new
                        {
                            token = new JwtSecurityTokenHandler().WriteToken(token),
                            Expiration = DateTime.Now.AddHours(1)
                        });

                    }
                }

                ModelState.AddModelError("Username", "Invalid Username or Password");
            }

            return BadRequest( new
            {
                ModelState, 
                loginDTO
            });
        }
    }
}