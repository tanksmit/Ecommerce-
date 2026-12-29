using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Order.API.Models;
using Order.API.Data;
using FluentValidation;

[Route("api/[controller]")]
[ApiController]
public class OrderDetailsController : ControllerBase
{
    #region Dependencies & Constructor

    private readonly OrderDbContext _context;
    private readonly IValidator<OrderDetail> _validator;

    public OrderDetailsController(OrderDbContext context, IValidator<OrderDetail> validator)
    {
        _context = context;
        _validator = validator;
    }

    #endregion

    #region GET Endpoints

    // GET: api/OrderDetail
    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderDetail>>> GetOrderDetail()
    {
        return await _context.OrderDetails.ToListAsync();
    }

    // GET: api/OrderDetail/5
    [HttpGet("{id}")]
    public async Task<ActionResult<OrderDetail>> GetOrderDetail(int id)
    {
        var orderdetail = await _context.OrderDetails.FindAsync(id);

        if (orderdetail == null)
        {
            return NotFound();
        }

        return orderdetail;
    }

    #endregion

    #region PUT Endpoints

    // PUT: api/OrderDetail/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutOrderDetail(int? id, OrderDetail orderdetail)
    {
        if (id != orderdetail.Id)
        {
            return BadRequest();
        }

        var validationResult = await _validator.ValidateAsync(orderdetail);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
        }

        _context.Entry(orderdetail).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!OrderDetailExists(id))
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

    // POST: api/OrderDetail
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<OrderDetail>> PostOrderDetail(OrderDetail orderdetail)
    {
        var validationResult = await _validator.ValidateAsync(orderdetail);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
        }

        _context.OrderDetails.Add(orderdetail);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetOrderDetail", new { id = orderdetail.Id }, orderdetail);
    }

    #endregion

    #region DELETE Endpoints

    // DELETE: api/OrderDetail/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOrderDetail(int? id)
    {
        var orderdetail = await _context.OrderDetails.FindAsync(id);
        if (orderdetail == null)
        {
            return NotFound();
        }

        _context.OrderDetails.Remove(orderdetail);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    #endregion

    #region Helpers

    private bool OrderDetailExists(int? id)
    {
        return _context.OrderDetails.Any(e => e.Id == id);
    }

    #endregion
}
