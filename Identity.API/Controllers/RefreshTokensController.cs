using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Identity.API.Models;
using Identity.API.Data;
using FluentValidation;

[Route("api/[controller]")]
[ApiController]
public class RefreshTokensController : ControllerBase
{
    #region Dependencies & Constructor

    private readonly IdentityDbContext _context;
    private readonly IValidator<RefreshToken> _validator;

    public RefreshTokensController(IdentityDbContext context, IValidator<RefreshToken> validator)
    {
        _context = context;
        _validator = validator;
    }

    #endregion

    #region GET Endpoints

    // GET: api/RefreshToken
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RefreshToken>>> GetRefreshToken()
    {
        return await _context.RefreshTokens.ToListAsync();
    }

    // GET: api/RefreshToken/5
    [HttpGet("{id}")]
    public async Task<ActionResult<RefreshToken>> GetRefreshToken(int id)
    {
        var refreshtoken = await _context.RefreshTokens.FindAsync(id);

        if (refreshtoken == null)
        {
            return NotFound();
        }

        return refreshtoken;
    }

    #endregion

    #region PUT Endpoints

    // PUT: api/RefreshToken/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutRefreshToken(int? id, RefreshToken refreshtoken)
    {
        if (id != refreshtoken.Id)
        {
            return BadRequest();
        }

        var validationResult = await _validator.ValidateAsync(refreshtoken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
        }

        _context.Entry(refreshtoken).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!RefreshTokenExists(id))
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

    // POST: api/RefreshToken
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<RefreshToken>> PostRefreshToken(RefreshToken refreshtoken)
    {
        var validationResult = await _validator.ValidateAsync(refreshtoken);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors.Select(e => new { e.PropertyName, e.ErrorMessage }));
        }

        _context.RefreshTokens.Add(refreshtoken);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetRefreshToken", new { id = refreshtoken.Id }, refreshtoken);
    }

    #endregion

    #region DELETE Endpoints

    // DELETE: api/RefreshToken/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRefreshToken(int? id)
    {
        var refreshtoken = await _context.RefreshTokens.FindAsync(id);
        if (refreshtoken == null)
        {
            return NotFound();
        }

        _context.RefreshTokens.Remove(refreshtoken);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    #endregion

    #region Helpers

    private bool RefreshTokenExists(int? id)
    {
        return _context.RefreshTokens.Any(e => e.Id == id);
    }

    #endregion
}
