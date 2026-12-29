using Microsoft.AspNetCore.Mvc;
using EmployeeManagementApi.Models;
using EmployeeManagementApi.Services;

namespace EmployeeManagementApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EmployeeController : ControllerBase
    {
        //private static readonly List<Employee> employees =
        //[
        //    new Employee(1, "Emman", "Lazo"),
        //    new Employee(2, "Rona Mae", "Corcino")
        //];
        private static readonly List<Employee> employees =
        [
            new Employee { Id = 1, Name = "Emman", LastName = "Lazo" },
            new Employee { Id = 2, Name = "Rona Mae", LastName = "Corcino" }
        ];

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Employee employee)
        {

            if (string.IsNullOrWhiteSpace(employee.Name))
            {
                return BadRequest("Employee name cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(employee.LastName))
            {
                return BadRequest("Employee last name cannot be empty.");
            }

            bool added = await _service.AddAsync(employee);

            if (!added)
            {
                return Conflict($"Employee with ID {employee.Id} already exists.");
            }

            return CreatedAtAction(
                nameof(GetById),
                new { id = employee.Id },
                employee
            );
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            _logger.LogInformation("GET employees endpoint called.");

            var employees = await _service.GetAllAsync();

            return Ok(employees);
        }



        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            Employee? employee = await _service.GetByIdAsync(id);

            if (employee is null)
            {
                return NotFound($"Employee with ID {id} not found.");
            }

            return Ok(employee);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Employee updatedEmployee)
        {
            Employee? updated = await _service.UpdateAsync(id, updatedEmployee);

            if (updated is null)
            {
                return NotFound($"Employee with ID {id} not found.");
            }

            return Ok(updated);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await _service.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound($"Employee with ID {id} not found.");
            }

            return Ok();
        }


        private readonly ILogger<EmployeeController> _logger;
        private readonly EmployeeService _service;

        public EmployeeController(
            ILogger<EmployeeController> logger,
            EmployeeService service)
        {
            _logger = logger;
            _service = service;
        }



        [HttpGet("search")]
public async Task<IActionResult> Search(
            [FromQuery] string? name,
            [FromQuery] string? lastName)
        {
            var results = (await _service.GetAllAsync()).AsEnumerable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                results = results.Where(e =>
                    e.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(lastName))
            {
                results = results.Where(e =>
                    e.LastName.Contains(lastName, StringComparison.OrdinalIgnoreCase));
            }

            return Ok(results.ToList());
        }




        //public record Employee(int Id, string Name, string LastName);
    }
}