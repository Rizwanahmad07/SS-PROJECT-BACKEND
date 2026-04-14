using CRUD.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.Students
                .Include(x => x.Country)
                .Include(x => x.State)
                .Include(x => x.District)
                .ToListAsync();

            return Ok(data);
        }
        [HttpPost]
        public async Task<IActionResult> Insert([FromBody] Student model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                _context.Students.Add(model);
                await _context.SaveChangesAsync();

                return Ok(model);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Student model)
        {
            var data = await _context.Students.FindAsync(id);

            if (data == null)
                return NotFound();

            data.FirstName = model.FirstName;
            data.Email = model.Email;
            data.Mobile = model.Mobile;
            data.CountryId = model.CountryId;
            data.StateId = model.StateId;
            data.DistrictId = model.DistrictId;
            data.Gender = model.Gender;

            await _context.SaveChangesAsync();

            return Ok(data);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _context.Students.FindAsync(id);

            if (data == null)
                return NotFound();

            _context.Students.Remove(data);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}