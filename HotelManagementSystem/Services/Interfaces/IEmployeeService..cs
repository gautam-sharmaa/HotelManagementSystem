using HotelManagementSystem.DTOs.Employee;

namespace HotelManagementSystem.Services.Interfaces
{
    public interface IEmployeeService
    {
        Task<List<EmployeeDto>> GetAllAsync();

        Task<EmployeeDto?> GetByIdAsync(int id);

        Task<(bool Success, string Message)> CreateAsync(
            CreateEmployeeDto dto);

        Task<(bool Success, string Message)> UpdateAsync(
            int id, UpdateEmployeeDto dto);

        Task<(bool Success, string Message)> DeleteAsync(int id);
    }
}