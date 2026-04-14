using CRUD.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class LanguageController : ControllerBase
{
    private readonly AppDbContext _context;

    public LanguageController(AppDbContext context)
    {
        _context = context;
    }

    // 🔹 GET ALL (Table Data)
    [HttpGet]
    public IActionResult GetAll()
    {
        var data = _context.Languages.ToList();
        return Ok(data);
    }

    // 🔹 GET BY ID (For Edit)
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var data = _context.Languages.Find(id);

        if (data == null)
            return NotFound();

        return Ok(data);
    }

    // 🔹 ADD LANGUAGE
    [HttpPost]
    public IActionResult Add(Language language)
    {
        _context.Languages.Add(language);
        _context.SaveChanges();
        return Ok("Language Added");
    }

    // 🔹 UPDATE LANGUAGE (Edit Button)
    [HttpPut]
    public IActionResult Update(Language language)
    {
        var data = _context.Languages.Find(language.Id);

        if (data == null)
            return NotFound();

        data.Name = language.Name;

        _context.SaveChanges();
        return Ok("Language Updated");
    }

    // 🔹 DELETE LANGUAGE
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var data = _context.Languages.Find(id);

        if (data == null)
            return NotFound();

        _context.Languages.Remove(data);
        _context.SaveChanges();
        return Ok("Language Deleted");
    }
}