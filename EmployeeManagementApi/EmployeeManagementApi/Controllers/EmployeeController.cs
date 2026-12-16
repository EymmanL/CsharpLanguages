using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EmployeeController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new[]
            {
                new
                {
                    Id = 1,
                    Name = "Emmanuel"
                },
                new
                {
                    Id = 2,
                    Name = "Juan"
                }
            });
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            return Ok(new
            {
                Id = id,
                Name = $"Employee {id}"
            });
        }
    }
}