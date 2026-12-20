using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EmployeeController : ControllerBase
    {
        private static readonly List<Employee> employees =
        [
            new Employee(1, "Emman", "Lazo"),
            new Employee(2, "Rona Mae", "Corcino")
        ];

        [HttpPost]
        public IActionResult Create([FromBody] Employee employee)
        {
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
            if (employees.Count == 0)
            {
                return NotFound("No employees found.");
            }
            else
            {
                return Ok(employees);
            }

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

        public record Employee(int Id, string Name, string LastName);
    }
}