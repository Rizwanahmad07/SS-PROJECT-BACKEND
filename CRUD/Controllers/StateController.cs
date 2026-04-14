using CRUD.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StateController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StateController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ GET ALL STATES WITH COUNTRY NAME
        [HttpGet]
        public IActionResult GetAll()
        {
            var data = _context.States
                .Include(s => s.Country)
                .Select(s => new
                {
                    s.Id,
                    s.Name,
                    s.CountryId,
                    CountryName = s.Country != null ? s.Country.Name : ""
                })
                .ToList();

            return Ok(data);
        }

        // ✅ GET STATE BY ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var data = _context.States.Find(id);

            if (data == null)
                return NotFound();

            return Ok(data);
        }

        // ✅ GET STATES BY COUNTRY ID (FOR DROPDOWN)
        [HttpGet("bycountry/{id}")]
        public IActionResult GetByCountry(int id)
        {
            var data = _context.States
                .Where(x => x.CountryId == id)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.CountryId
                })
                .ToList();

            return Ok(data);
        }

        // ✅ ADD STATE
        [HttpPost]
        public IActionResult Add(State state)
        {
            _context.States.Add(state);
            _context.SaveChanges();

            return Ok("State Added Successfully");
        }

        // ✅ UPDATE STATE
        [HttpPut]
        public IActionResult Update(State state)
        {
            var data = _context.States.Find(state.Id);

            if (data == null)
                return NotFound();

            data.Name = state.Name;
            data.CountryId = state.CountryId;

            _context.SaveChanges();

            return Ok("State Updated Successfully");
        }

        // ✅ DELETE STATE
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var data = _context.States.Find(id);

            if (data == null)
                return NotFound();

            _context.States.Remove(data);
            _context.SaveChanges();

            return Ok("State Deleted Successfully");
        }
    }
}