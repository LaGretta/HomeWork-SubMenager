using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SubMenager.Data;
using SubMenager.Models;

namespace SubMenager.Controllers;

[ApiController]
[Route("api/[controller]")] 
public class UserController : ControllerBase
{
  private readonly AppDbContext _context;
  public UserController(AppDbContext context)
  {
    _context = context;
  }

  [HttpGet("start-with-a")]
  public async Task<IActionResult> GetA()
  {
    var findA = _context.Users.Where(n => n.FirstName.StartsWith("A")).ToListAsync();
    return Ok(findA);
  }

  [HttpGet("with-subscriptions")]
  public async Task<IActionResult> GetWithSubscriptions()
  {
    var findSub = _context.Users.Where(s => s.Subscriptions.Any()).ToListAsync();
    return Ok(findSub);
  }

  [HttpGet("premium-top-5")]
  public async Task<IActionResult> GetPremiumTop5()
  {
    var result = await _context.Users
      .Where(s => s.Subscriptions.Any(s => s.Type == SubscriptionType.Premium))
      .Select(u => u.FirstName)
      .Take(5)
      .ToListAsync();
    return Ok(result);
  }

  [HttpGet("most-active")]
  public async Task<IActionResult> GetMostActive()
  {
    var result = await _context.Users
      .OrderByDescending(u => u.Subscriptions.Count)
      .FirstOrDefaultAsync();
    return Ok(result);
  }

  [HttpGet("expired-free")]
  public async Task<IActionResult> GetExpiredFree()
  {
    var result = await _context.Subscriptions
      .Where(s => s.Type == SubscriptionType.Free && s.EndDate < DateTime.Now)
      .ToListAsync();
    return Ok(result);
  }
}