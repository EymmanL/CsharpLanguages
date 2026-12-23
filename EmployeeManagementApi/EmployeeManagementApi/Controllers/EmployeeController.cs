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
        public IActionResult Create([FromBody] Employee employee)
        {
            if (employee.Id <= 0)
            {
                return BadRequest("Employee ID must be greater than 0.");
            }

            if (string.IsNullOrWhiteSpace(employee.Name))
            {
                return BadRequest("Employee name cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(employee.LastName))
            {
                return BadRequest("Employee last name cannot be empty.");
            }

            bool added = _service.Add(employee);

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
        public IActionResult Get()
        {
            _logger.LogInformation("GET employees endpoint called.");

            return Ok(_service.GetAll());
        }


        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            Employee? employee = _service.GetById(id);
            //instead of using the following code in the controller, we can use the service to get the employee by ID
            //Employee? employee = employees.FirstOrDefault(e => e.Id == id);



            if (employee is null)
            {
                return NotFound($"Employee with ID {id} not found.");
            }

            return Ok(employee);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Employee updatedEmployee)
        {
            Employee? updated = _service.Update(id, updatedEmployee);

            if (updated is null)
            {
                return NotFound($"Employee with ID {id} not found.");
            }

            return Ok(updated);
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            bool deleted = _service.Delete(id);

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
        public IActionResult Search(
            [FromQuery] string? name,
            [FromQuery] string? lastName)
        {
            var results = _service.GetAll().AsEnumerable();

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