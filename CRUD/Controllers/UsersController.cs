using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;

    public UsersController(AppDbContext context)
    {
        _context = context;
    }

    // ✅ GET ALL USERS
    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _context.Users.ToListAsync();
        return Ok(users);
    }

    // ✅ CREATE USER
    [HttpPost]
    public async Task<IActionResult> CreateUser(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Ok(user);
    }

    // ✅ UPDATE USER
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(int id, User updatedUser)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
            return NotFound();

        // 🔥 FIX: use Username (not Name/Email)
        user.Username = updatedUser.Username;
        user.Password = updatedUser.Password;
        user.Role = updatedUser.Role;

        await _context.SaveChangesAsync();

        return Ok(user);
    }

    // ✅ DELETE USER
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
            return NotFound();

        // 🚫 Prevent deleting SuperAdmin
        if ((user.Role ?? "").ToLower() == "superadmin")
            return BadRequest("Cannot delete Super Admin");

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        return Ok();
    }
}