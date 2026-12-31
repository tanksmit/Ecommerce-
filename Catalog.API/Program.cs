using Catalog.API.Data;
using Catalog.API.Exceptions;
using Catalog.API.Models;
using Catalog.API.Validation;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddScoped<IValidator<Product>, Val_Product>();
builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<CatalogDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CatalogConnection")));

var app = builder.Build();
app.UseExceptionHandler();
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
    Service = "Catalog.API",
    Framework = ".NET 10.0",
    Database = "CatalogDb",
    Status = "Running"
}));

app.Run();
