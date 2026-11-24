using HotelManagementSystem.DTOs.Employee;
using HotelManagementSystem.Models;
using HotelManagementSystem.Repositories.Interfaces;
using HotelManagementSystem.Services.Interfaces;

namespace HotelManagementSystem.Services.Implementations
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        // GET ALL EMPLOYEES
        public async Task<List<EmployeeDto>> GetAllAsync()
        {
            var employees = await _employeeRepository.GetAllAsync();

            return employees.Select(e => MapToDto(e)).ToList();
        }

        // GET EMPLOYEE BY ID
        public async Task<EmployeeDto?> GetByIdAsync(int id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);

            if (employee == null)
                return null;

            return MapToDto(employee);
        }

        // CREATE EMPLOYEE
        public async Task<(bool Success, string Message)> CreateAsync(
            CreateEmployeeDto dto)
        {
            // Check duplicate email
            var existingEmployee =
                await _employeeRepository.GetByEmailAsync(dto.Email);

            if (existingEmployee != null)
            {
                return (false, "An employee with this email already exists.");
            }

            // Validate department
            var departmentExists =
                await _employeeRepository.DepartmentExistsAsync(dto.DepartmentId);

            if (!departmentExists)
            {
                return (false, "Invalid department selected.");
            }

            // Map DTO to entity
            var employee = new Employee
            {
                FirstName = dto.FirstName.Trim(),
                LastName = dto.LastName.Trim(),
                Email = dto.Email.Trim(),
                PhoneNumber = dto.PhoneNumber.Trim(),
                Address = dto.Address,
                DateOfBirth = dto.DateOfBirth,
                JoiningDate = dto.JoiningDate,
                Salary = dto.Salary,
                DepartmentId = dto.DepartmentId,
                IsActive = true,
                CreatedOn = DateTime.UtcNow
            };

            await _employeeRepository.AddAsync(employee);

            return (true, "Employee created successfully.");
        }

        // UPDATE EMPLOYEE
        public async Task<(bool Success, string Message)> UpdateAsync(
            int id, UpdateEmployeeDto dto)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);

            if (employee == null)
            {
                return (false, "Employee not found.");
            }

            // Check email uniqueness excluding current employee
            var existingEmployee =
                await _employeeRepository.GetByEmailAsync(dto.Email);

            if (existingEmployee != null &&
                existingEmployee.EmployeeId != id)
            {
                return (false, "Email is already being used by another employee.");
            }

            // Validate department
            var departmentExists =
                await _employeeRepository.DepartmentExistsAsync(dto.DepartmentId);

            if (!departmentExists)
            {
                return (false, "Invalid department selected.");
            }

            employee.FirstName = dto.FirstName.Trim();
            employee.LastName = dto.LastName.Trim();
            employee.Email = dto.Email.Trim();
            employee.PhoneNumber = dto.PhoneNumber.Trim();
            employee.Address = dto.Address;
            employee.DateOfBirth = dto.DateOfBirth;
            employee.JoiningDate = dto.JoiningDate;
            employee.Salary = dto.Salary;
            employee.DepartmentId = dto.DepartmentId;
            employee.IsActive = dto.IsActive;

            await _employeeRepository.UpdateAsync(employee);

            return (true, "Employee updated successfully.");
        }

        // DELETE EMPLOYEE
        public async Task<(bool Success, string Message)> DeleteAsync(int id)
        {
            var employee = await _employeeRepository.GetByIdAsync(id);

            if (employee == null)
            {
                return (false, "Employee not found.");
            }

            // await _employeeRepository.DeleteAsync(employee);

            employee.IsActive = false;
            await _employeeRepository.UpdateAsync(employee);

            return (true, "Employee deleted successfully.");
        }

        // MAPPING ENTITY TO DTO
        private static EmployeeDto MapToDto(Employee employee)
        {
            return new EmployeeDto
            {
                EmployeeId = employee.EmployeeId,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                FullName = $"{employee.FirstName} {employee.LastName}",
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                Address = employee.Address,
                DateOfBirth = employee.DateOfBirth,
                JoiningDate = employee.JoiningDate,
                Salary = employee.Salary,
                IsActive = employee.IsActive,
                DepartmentId = employee.DepartmentId,
                DepartmentName = employee.Department?.DepartmentName ?? string.Empty
            };
        }
    }
}