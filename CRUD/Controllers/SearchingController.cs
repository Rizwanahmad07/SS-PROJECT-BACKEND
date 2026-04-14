using CRUD.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SearchingController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SearchingController(AppDbContext context)
        {
            _context = context;
        }

        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.Searchings
                .Include(x => x.Country)
                .Include(x => x.State)
                .Include(x => x.District)
                .ToListAsync();

            return Ok(data);
        }

        // GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _context.Searchings
                .Include(x => x.Country)
                .Include(x => x.State)
                .Include(x => x.District)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (data == null)
                return NotFound();

            return Ok(data);
        }

        // INSERT
        [HttpPost]
        public async Task<IActionResult> Insert(Searching model)
        {
            _context.Searchings.Add(model);
            await _context.SaveChangesAsync();

            return Ok(model);
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Searching model)
        {
            var data = await _context.Searchings.FindAsync(id);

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

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _context.Searchings.FindAsync(id);

            if (data == null)
                return NotFound();

            _context.Searchings.Remove(data);
            await _context.SaveChangesAsync();

            return Ok("Deleted Successfully");
        }

        // SEARCH BY NAME / EMAIL
        [HttpGet("search/{text}")]
        public async Task<IActionResult> Search(string text)
        {
            var data = await _context.Searchings
                .Include(x => x.Country)
                .Include(x => x.State)
                .Include(x => x.District)
                .Where(x =>
                    x.FirstName.Contains(text) ||
                    x.Email.Contains(text))
                .ToListAsync();

            return Ok(data);
        }
    }
}