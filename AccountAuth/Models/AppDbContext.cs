using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AccountAuth.Models
{
    public class AppDbContext : IdentityDbContext
    {

        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public AppDbContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
        { }
    
    }
}