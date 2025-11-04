using Microsoft.EntityFrameworkCore;
using ProductApi.Models;
using ProductApi.Repositories;
using ProductApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("constr")));

builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorApps", policy =>
    {
        policy.WithOrigins("Url");
        policy.AllowAnyHeader();
        policy.AllowAnyHeader();
    });

    options.AddPolicy("ReactApps", policy =>
   {
       policy.WithOrigins("Url");
       policy.AllowAnyHeader();
       policy.AllowAnyHeader();
   });
    
     options.AddPolicy("AngularApps", policy =>
    {
        policy.WithOrigins("Url");
        policy.AllowAnyHeader();
        policy.AllowAnyHeader();
    });
});



builder.Services.AddEndpointsApiExplorer(); // 👈 مهم لـ Swagger

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.UseCors("AngularApps");

app.Run();
