using ProjectService.Models;

namespace ProjectService.Repositories;

public interface IProjectRepository
{
    Task<IEnumerable<Project>> GetAllAsync();
    Task<Project?> GetByIdAsync(int id);
    Task AddAsync(Project project);
    Task UpdateAsync(Project project);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<bool> IsEmployeeAssignedAsync(int projectId, int employeeId);
    Task AssignEmployeeAsync(ProjectEmployee entry);
    Task RemoveEmployeeAsync(int projectId, int employeeId);
}
