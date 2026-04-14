using CRUD.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class CountryController : ControllerBase
{
    private readonly AppDbContext _context;

    public CountryController(AppDbContext context)
    {
        _context = context;
    }

    // GET ALL
    [HttpGet]
    public IActionResult GetCountries()
    {
        var data = _context.Countries.ToList();
        return Ok(data);
    }

    // GET BY ID
    [HttpGet("{id}")]
    public IActionResult GetCountry(int id)
    {
        var data = _context.Countries.Find(id);

        if (data == null)
            return NotFound();

        return Ok(data);
    }

    // ADD
    [HttpPost]
    public IActionResult AddCountry(Country country)
    {
        _context.Countries.Add(country);
        _context.SaveChanges();
        return Ok("Country Added");
    }

    // UPDATE
    [HttpPut]
    public IActionResult UpdateCountry(Country country)
    {
        _context.Countries.Update(country);
        _context.SaveChanges();
        return Ok("Country Updated");
    }

    // DELETE
    [HttpDelete("{id}")]
    public IActionResult DeleteCountry(int id)
    {
        var data = _context.Countries.Find(id);

        if (data == null)
            return NotFound();

        _context.Countries.Remove(data);
        _context.SaveChanges();
        return Ok("Country Deleted");
    }
}