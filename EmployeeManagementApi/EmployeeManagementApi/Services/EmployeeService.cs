using EmployeeManagementApi.Models;
using EmployeeManagementApi.Data;

namespace EmployeeManagementApi.Services
{
    public class EmployeeService
    {
        private readonly AppDbContext _context;

        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }

        public List<Employee> GetAll()
        {
            return _context.Employees.ToList();
        }

        public Employee? GetById(int id)
        {
            return _context.Employees.FirstOrDefault(e => e.Id == id);
        }

        public bool Add(Employee employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();

            return true;
        }


        public Employee? Update(int id, Employee updatedEmployee)
        {
            Employee? employee = _context.Employees
                .FirstOrDefault(e => e.Id == id);

            if (employee is null)
            {
                return null;
            }

            employee.Name = updatedEmployee.Name;
            employee.LastName = updatedEmployee.LastName;

            _context.SaveChanges();

            return employee;
        }



        public bool Delete(int id)
        {
            Employee? employee = _context.Employees
                .FirstOrDefault(e => e.Id == id);

            if (employee is null)
            {
                return false;
            }

            _context.Employees.Remove(employee);
            _context.SaveChanges();

            return true;
        }

    }
}