using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Order.API.Models;
using Order.API.Data;
using FluentValidation;

[Route("api/[controller]")]
[ApiController]
public class OrderAuditLogsController : ControllerBase
{
    #region Dependencies & Constructor

    private readonly OrderDbContext _context;
    private readonly IValidator<OrderAuditLog> _validator;

    public OrderAuditLogsController(OrderDbContext context, IValidator<OrderAuditLog> validator)
    {
        _context = context;
        _validator = validator;
    }

    #endregion

    #region GET Endpoints

    // GET: api/OrderAuditLog
    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderAuditLog>>> GetOrderAuditLog()
    {
        return await _context.OrderAuditLogs.ToListAsync();
    }

    // GET: api/OrderAuditLog/5
    [HttpGet("{id}")]
    public async Task<ActionResult<OrderAuditLog>> GetOrderAuditLog(int id)
    {
        var orderauditlog = await _context.OrderAuditLogs.FindAsync(id);

        if (orderauditlog == null)
        {
            return NotFound();
        }

        return orderauditlog;
    }

    #endregion

    #region PUT Endpoints

    // PUT: api/OrderAuditLog/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutOrderAuditLog(int? id, OrderAuditLog orderauditlog)
    {
        if (id != orderauditlog.Id)
        {
            return BadRequest();
        }

        var validationResult = await _validator.ValidateAsync(orderauditlog);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
        }

        _context.Entry(orderauditlog).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!OrderAuditLogExists(id))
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

    // POST: api/OrderAuditLog
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<OrderAuditLog>> PostOrderAuditLog(OrderAuditLog orderauditlog)
    {
        var validationResult = await _validator.ValidateAsync(orderauditlog);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
        }

        _context.OrderAuditLogs.Add(orderauditlog);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetOrderAuditLog", new { id = orderauditlog.Id }, orderauditlog);
    }

    #endregion

    #region DELETE Endpoints

    // DELETE: api/OrderAuditLog/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOrderAuditLog(int? id)
    {
        var orderauditlog = await _context.OrderAuditLogs.FindAsync(id);
        if (orderauditlog == null)
        {
            return NotFound();
        }

        _context.OrderAuditLogs.Remove(orderauditlog);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    #endregion

    #region Helpers

    private bool OrderAuditLogExists(int? id)
    {
        return _context.OrderAuditLogs.Any(e => e.Id == id);
    }

    #endregion
}
