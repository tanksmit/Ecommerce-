using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Order.API.Data;
using Order.API.DTOs;
using Order.API.Models;
using Order.API.Services;
using Order.API.Validation;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<IValidator<Order.API.Models.Order>, Val_Order>();
builder.Services.AddScoped<IValidator<OrderDto>, Val_OrderDto>();
builder.Services.AddScoped<IValidator<OrderDetail>, Val_OrderDetail>();
builder.Services.AddScoped<IValidator<OrderAuditLog>, Val_OrderAuditLog>();
builder.Services.AddOpenApi();

var catalogBaseUrl = builder.Configuration["ServiceUrls:CatalogApi"]
    ?? throw new InvalidOperationException("CatalogApi URL is missing in configuration.");

builder.Services.AddHttpClient<ICatalogClient, CatalogClient>(client =>
{
    client.BaseAddress = new Uri(catalogBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(10);
});

builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("OrderConnection")));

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
    Service = "Order.API",
    Framework = ".NET 10.0",
    Database = "OrderDb",
    Status = "Running"
}));

app.Run();
