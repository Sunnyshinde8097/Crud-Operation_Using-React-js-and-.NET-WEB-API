using CrudOperations.Data;
using CrudOperations.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrudOperations.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public EmployeesController(AppDbContext db) => _db = db;

        // GET: api/employees
        [HttpGet]
        public async Task<ActionResult> GetAll(int page = 1, int pageSize = 5)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 5;

            var totalCount = await _db.Employees.CountAsync();

            var list = await _db.Employees
                .AsNoTracking()
                .OrderBy(e => e.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            return Ok(new
            {
                items = list,
                totalCount,
                totalPages,
                currentPage = page,
                pageSize
            });
        }


        // GET: api/employees/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Employee>> GetById(int id)
        {
            var item = await _db.Employees.FindAsync(id);
            return item is null ? NotFound() : Ok(item);
        }

        // POST: api/employees
        [HttpPost]
        public async Task<ActionResult<Employee>> Create(Employee employee)
        {
            if (string.IsNullOrWhiteSpace(employee.Name) || string.IsNullOrWhiteSpace(employee.Email))
                return BadRequest("Name and Email are required.");

            var exists = await _db.Employees.AnyAsync(e => e.Email == employee.Email);
            if (exists) return Conflict("Email already exists.");

            _db.Employees.Add(employee);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = employee.Id }, employee);
        }

        // PUT: api/employees/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Employee update)
        {
            if (id != update.Id) return BadRequest("ID mismatch.");

            var existing = await _db.Employees.FindAsync(id);
            if (existing is null) return NotFound();

            // LINQ entity updates
            existing.Name = update.Name;
            existing.Email = update.Email;
            existing.Phone = update.Phone;
            existing.IsActive = update.IsActive;

            await _db.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/employees/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _db.Employees.FindAsync(id);
            if (existing is null) return NotFound();

            _db.Employees.Remove(existing);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
