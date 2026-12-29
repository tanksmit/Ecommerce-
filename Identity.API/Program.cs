using FluentValidation;
using Identity.API.Data;
using Identity.API.Models;
using Identity.API.Validation;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<IValidator<User>, Val_User>();
builder.Services.AddScoped<IValidator<RefreshToken>, Val_RefreshToken>();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<IdentityDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.MapGet("/", () => Results.Ok(new
{
    Service = "Identity.API",
    Framework = ".NET 10.0",
    Database = "IdentityDb",
    Status = "Running"
}));

app.Run();
