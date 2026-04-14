using CRUD.Models;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class CustomerController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public CustomerController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    // ✅ GET
    [HttpGet]
    public IActionResult Get()
    {
        var data = _context.Customers.ToList();
        return Ok(data);
    }

    // ✅ POST (Image Upload)
    [HttpPost]
    public async Task<IActionResult> Add([FromForm] Customer customer, IFormFile file)
    {
        if (file != null)
        {
            var folder = Path.Combine(_env.WebRootPath, "images");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var path = Path.Combine(folder, fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            customer.ImagePath = fileName;
        }

        _context.Customers.Add(customer);
        _context.SaveChanges();

        return Ok("Customer Added");
    }

    // ✅ DELETE
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var data = _context.Customers.Find(id);
        if (data == null) return NotFound();

        _context.Customers.Remove(data);
        _context.SaveChanges();

        return Ok("Deleted");
    }
}