using CRUD.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DistrictController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DistrictController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ GET ALL DISTRICTS WITH COUNTRY + STATE
        [HttpGet]
        public IActionResult GetAll()
        {
            var data = _context.Districts
                .Include(d => d.Country)
                .Include(d => d.State)
                .Select(d => new
                {
                    d.Id,
                    d.Name,
                    d.CountryId,
                    d.StateId,
                    CountryName = d.Country != null ? d.Country.Name : "",
                    StateName = d.State != null ? d.State.Name : ""
                })
                .ToList();

            return Ok(data);
        }

        // ✅ GET DISTRICT BY ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var data = _context.Districts.Find(id);

            if (data == null)
                return NotFound();

            return Ok(data);
        }

        // ✅ GET DISTRICTS BY STATE ID (FOR DROPDOWN)
        [HttpGet("bystate/{id}")]
        public IActionResult GetByState(int id)
        {
            var data = _context.Districts
                .Where(x => x.StateId == id)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.CountryId,
                    x.StateId
                })
                .ToList();

            return Ok(data);
        }

        // ✅ ADD DISTRICT
        [HttpPost]
        public IActionResult Add(District district)
        {
            _context.Districts.Add(district);
            _context.SaveChanges();

            return Ok("District Added Successfully");
        }

        // ✅ UPDATE DISTRICT
        [HttpPut]
        public IActionResult Update(District district)
        {
            var data = _context.Districts.Find(district.Id);

            if (data == null)
                return NotFound();

            data.Name = district.Name;
            data.CountryId = district.CountryId;
            data.StateId = district.StateId;

            _context.SaveChanges();

            return Ok("District Updated Successfully");
        }

        // ✅ DELETE DISTRICT
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var data = _context.Districts.Find(id);

            if (data == null)
                return NotFound();

            _context.Districts.Remove(data);
            _context.SaveChanges();

            return Ok("District Deleted Successfully");
        }
    }
}