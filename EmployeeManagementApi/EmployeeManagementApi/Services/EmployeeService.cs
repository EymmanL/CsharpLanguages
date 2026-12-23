using EmployeeManagementApi.Models;

namespace EmployeeManagementApi.Services
{
    public class EmployeeService
    {
        private readonly List<Employee> _employees =
        [
            new Employee { Id = 1, Name = "Emman", LastName = "Lazo" },
            new Employee { Id = 2, Name = "Rona Mae", LastName = "Corcino" }
        ];

        public List<Employee> GetAll()
        {
            return _employees;
        }
        public Employee? GetById(int id)
        {
            return _employees.FirstOrDefault(e => e.Id == id);
        }

        public bool Add(Employee employee)
        {
            if (_employees.Any(e => e.Id == employee.Id))
            {
                return false;
            }

            _employees.Add(employee);
            return true;
        }
        public Employee? Update(int id, Employee updatedEmployee)
        {
            int index = _employees.FindIndex(e => e.Id == id);

            if (index == -1)
            {
                return null;
            }

            updatedEmployee.Id = id;
            _employees[index] = updatedEmployee;

            return _employees[index];
        }

        public bool Delete(int id)
        {
            int index = _employees.FindIndex(e => e.Id == id);

            if (index == -1)
            {
                return false;
            }

            _employees.RemoveAt(index);
            return true;
        }

    }
}