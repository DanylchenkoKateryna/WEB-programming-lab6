using EmployeeService.Models;
using EmployeeService.Models.Dtos;
using EmployeeService.Repositories;

namespace EmployeeService.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _repo;

    public EmployeeService(IEmployeeRepository repo) => _repo = repo;

    public async Task<IEnumerable<EmployeeDto>> GetAllAsync()
    {
        var employees = await _repo.GetAllAsync();
        return employees.Select(ToDto);
    }

    public async Task<EmployeeDto?> GetByIdAsync(int id)
    {
        var employee = await _repo.GetByIdAsync(id);
        return employee == null ? null : ToDto(employee);
    }

    public async Task<EmployeeDto> CreateAsync(CreateEmployeeRequest request)
    {
        var employee = new Employee
        {
            FirstName  = request.FirstName,
            LastName   = request.LastName,
            Email      = request.Email,
            Position   = request.Position,
            Department = request.Department,
            HireDate   = request.HireDate,
            Salary     = request.Salary
        };
        await _repo.AddAsync(employee);
        return ToDto(employee);
    }

    public async Task<bool> UpdateAsync(int id, UpdateEmployeeRequest request)
    {
        if (!await _repo.ExistsAsync(id)) return false;

        var employee = new Employee
        {
            Id         = id,
            FirstName  = request.FirstName,
            LastName   = request.LastName,
            Email      = request.Email,
            Position   = request.Position,
            Department = request.Department,
            HireDate   = request.HireDate,
            Salary     = request.Salary
        };
        await _repo.UpdateAsync(employee);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (!await _repo.ExistsAsync(id)) return false;
        await _repo.DeleteAsync(id);
        return true;
    }

    private static EmployeeDto ToDto(Employee e) => new()
    {
        Id         = e.Id,
        FirstName  = e.FirstName,
        LastName   = e.LastName,
        FullName   = $"{e.FirstName} {e.LastName}",
        Email      = e.Email,
        Position   = e.Position,
        Department = e.Department,
        HireDate   = e.HireDate,
        Salary     = e.Salary
    };
}
