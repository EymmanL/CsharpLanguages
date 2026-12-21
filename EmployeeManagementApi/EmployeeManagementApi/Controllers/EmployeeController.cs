using Microsoft.AspNetCore.Mvc;
using EmployeeManagementApi.Models;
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

            bool exists = employees.Any(e => e.Id == employee.Id);

            if (exists)
            {
                return Conflict($"Employee with ID {employee.Id} already exists.");
            }

            employees.Add(employee);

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
            return Ok(employees);
        }


        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            Employee? employee = employees.FirstOrDefault(e => e.Id == id);

            if (employee is null)
            {
                return NotFound($"Employee with ID {id} not found.");
            }

            return Ok(employee);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Employee updatedEmployee)
        {
            int index = employees.FindIndex(e => e.Id == id);

            if (index == -1)
            {
                return NotFound($"Employee with ID {id} not found.");
            }

            updatedEmployee.Id = id;
            employees[index] = updatedEmployee;
            //employees[index] = updatedEmployee with { Id = id };

            return Ok(employees[index]);
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            int index = employees.FindIndex(e => e.Id == id);

            if (index == -1)
            {
                return NotFound($"Employee with ID {id} not found.");
            }

            employees.RemoveAt(index);

            return Ok();
        }

        private readonly ILogger<EmployeeController> _logger;

        public EmployeeController(ILogger<EmployeeController> logger)
        {
            _logger = logger;
        }

        //public record Employee(int Id, string Name, string LastName);
    }
}