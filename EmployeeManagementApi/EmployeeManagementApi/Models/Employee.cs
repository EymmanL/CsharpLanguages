using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementApi.Models
{
    public class Employee
    {
        [Range(1, int.MaxValue, ErrorMessage = "Employee ID must be greater than 0.")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Employee name is required. Idiot")]
        [RegularExpression(@".*\S.*", ErrorMessage = "Employee name cannot be blank.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required. Bitch")]
        [RegularExpression(@".*\S.*", ErrorMessage = "Last name cannot be blank.")]
        public string LastName { get; set; } = string.Empty;
    }
}