using System.Text;
using JwtProj.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// close on medel state filter
builder.Services.AddControllers().ConfigureApiBehaviorOptions(op => op.SuppressModelStateInvalidFilter = true);

builder.Services.AddAuthorization();

builder.Services.AddDbContext<AppDbContext>(op => op.UseSqlServer(builder.Configuration["ConnectionStrings:Default"]));


// builder.Services.AddAuthentication(op =>
// {
//     op.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//     op.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
//     op.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;

// }).AddJwtBearer(op =>
// {
//     op.SaveToken = true;
//     op.RequireHttpsMetadata = true;
//     op.TokenValidationParameters = new TokenValidationParameters()
//     {
//         ValidateIssuer = true,
//         ValidIssuer = "",
//         ValidateAudience = true,
//         ValidAudience = "",
//         IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("")),
//     };
// });


builder.Services.AddAuthentication(op =>
{
    op.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    op.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    op.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(op =>
{
    op.TokenValidationParameters = new TokenValidationParameters()
    {
        
    };
});






















builder.Services.AddIdentity<AppUser, IdentityRole>(op =>
{
    op.Password.RequireUppercase = false;
    op.Password.RequireLowercase = true;
    op.Password.RequiredLength = 4;
    op.Password.RequireNonAlphanumeric = false;
    op.Password.RequireDigit = true;
}
).AddEntityFrameworkStores<AppDbContext>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();

app.UseAuthentication();

app.UseAuthorization();

app.UseStaticFiles();

app.UseHttpsRedirection();




app.Run();
