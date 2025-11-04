using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JwtProj.DTOs
{
    public class SignInDTO
    {
        public string? Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
    }
}