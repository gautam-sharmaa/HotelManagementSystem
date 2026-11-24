using HotelManagementSystem.DTOs.Department;

namespace HotelManagementSystem.Repositories.Interfaces
{
    public interface IDepartmentRepository
    {
        Task<List<DepartmentDto>> GetActiveDepartmentsAsync();
    }
}
