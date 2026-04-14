using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class DashboardController : ControllerBase
{
    private readonly AppDbContext _context;

    public DashboardController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult GetDashboard()
    {
        var data = new
        {
            users = _context.Users.Count(),
            students = _context.Students.Count(),
            countries = _context.Countries.Count(),
            states = _context.States.Count(),
            districts = _context.Districts.Count()
        };

        return Ok(data);
    }
}