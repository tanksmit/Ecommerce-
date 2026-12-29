using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Order.API.Data;
using Order.API.DTOs;
using Order.API.Models;
using Order.API.Services;

namespace Order.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrdersController : ControllerBase
{
    #region Dependencies & Constructor

    private readonly OrderDbContext _context;
    private readonly ICatalogClient _catalogClient;
    private readonly IValidator<Models.Order> _validator;
    private readonly IValidator<OrderDto> _orderDtoValidator;

    public OrdersController(
        OrderDbContext context,
        ICatalogClient catalogClient,
        IValidator<Models.Order> validator,
        IValidator<OrderDto> orderDtoValidator)
    {
        _context = context;
        _catalogClient = catalogClient;
        _validator = validator;
        _orderDtoValidator = orderDtoValidator;
    }

    #endregion

    #region GET Endpoints

    // GET: api/Orders
    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetOrder()
    {
        var orders = await _context.Orders
            .Include(o => o.OrderDetails)
            .ToListAsync();

        return orders.Select(MapToDto).ToList();
    }

    // GET: api/Orders/5
    [HttpGet("{id}")]
    public async Task<ActionResult<OrderDto>> GetOrder(int id)
    {
        var order = await _context.Orders
            .Include(o => o.OrderDetails)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
        {
            return NotFound();
        }

        return MapToDto(order);
    }

    #endregion

    #region PUT Endpoints

    // PUT: api/Orders/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutOrder(int? id, Models.Order order)
    {
        if (id != order.Id)
        {
            return BadRequest();
        }

        var validationResult = await _validator.ValidateAsync(order);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
        }

        _context.Entry(order).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!OrderExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    #endregion

    #region POST Endpoints

    // POST: api/Orders (Fetch real ProductName & UnitPrice from Catalog.API)
    [HttpPost]
    public async Task<ActionResult<OrderDto>> PostOrder([FromBody] OrderDto dto)
    {
        var validationResult = await _orderDtoValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
        }

        
        
        var orderDetails = new List<OrderDetail>();

        try
        {
            foreach (var item in dto.OrderDetails)
            {
                var catalogProduct = await _catalogClient.GetProductByIdAsync(item.ProductId);

                if (catalogProduct is null)
                {
                    return BadRequest(new
                    {
                        Message = $"Product with ID {item.ProductId} does not exist in Catalog."
                    });
                }

                if (catalogProduct.StockQuantity < item.Quantity)
                {
                    return BadRequest(new
                    {
                        Message = $"Insufficient stock for '{catalogProduct.Name}'. Available: {catalogProduct.StockQuantity}, Requested: {item.Quantity}."
                    });
                }

                orderDetails.Add(new OrderDetail
                {
                    ProductId = catalogProduct.Id,
                    ProductName = catalogProduct.Name,
                    UnitPrice = catalogProduct.Price,
                    Quantity = item.Quantity
                });
            }
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                Message = "Catalog service is currently unreachable. Please try again later.",
                Detail = ex.Message
            });
        }

        var order = new Models.Order
        {
            UserId = dto.UserId,
            Status = "Pending",
            InvoiceUrl = null,
            CreatedAt = DateTime.UtcNow,
            OrderDetails = orderDetails,
            TotalAmount = orderDetails.Sum(d => d.UnitPrice * d.Quantity)
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        var resultDto = MapToDto(order);
        return CreatedAtAction(nameof(GetOrder), new { id = resultDto.Id }, resultDto);
    }

    #endregion

    #region DELETE Endpoints

    // DELETE: api/Orders/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOrder(int? id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null)
        {
            return NotFound();
        }

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    #endregion

    #region Helpers

    private bool OrderExists(int? id)
    {
        return _context.Orders.Any(e => e.Id == id);
    }

    private static OrderDto MapToDto(Models.Order o) => new()
    {
        Id = o.Id,
        UserId = o.UserId,
        TotalAmount = o.TotalAmount,
        Status = o.Status,
        InvoiceUrl = o.InvoiceUrl,
        CreatedAt = o.CreatedAt,
        OrderDetails = o.OrderDetails.Select(d => new OrderDetailDto
        {
            Id = d.Id,
            OrderId = d.OrderId,
            ProductId = d.ProductId,
            ProductName = d.ProductName,
            UnitPrice = d.UnitPrice,
            Quantity = d.Quantity
        }).ToList()
    };

    #endregion
}
