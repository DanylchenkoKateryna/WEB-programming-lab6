using ProjectService.Models.Dtos;

namespace ProjectService.Services;

public interface IProjectService
{
    Task<IEnumerable<ProjectDto>> GetAllAsync();
    Task<ProjectDto?> GetByIdAsync(int id);
    Task<ProjectDto> CreateAsync(CreateProjectRequest request);
    Task<bool> UpdateAsync(int id, UpdateProjectRequest request);
    Task<bool> DeleteAsync(int id);
    Task<(bool success, string error)> AssignEmployeeAsync(int projectId, AssignEmployeeRequest request);
    Task<bool> RemoveEmployeeAsync(int projectId, int employeeId);
}
