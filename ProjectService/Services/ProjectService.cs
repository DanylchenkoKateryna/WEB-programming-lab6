using ProjectService.HttpClients;
using ProjectService.Models;
using ProjectService.Models.Dtos;
using ProjectService.Repositories;

namespace ProjectService.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _repo;
    private readonly IEmployeeServiceClient _employeeClient;

    public ProjectService(IProjectRepository repo, IEmployeeServiceClient employeeClient)
    {
        _repo           = repo;
        _employeeClient = employeeClient;
    }

    public async Task<IEnumerable<ProjectDto>> GetAllAsync()
    {
        var projects = await _repo.GetAllAsync();
        return await Task.WhenAll(projects.Select(BuildDtoAsync));
    }

    public async Task<ProjectDto?> GetByIdAsync(int id)
    {
        var project = await _repo.GetByIdAsync(id);
        return project == null ? null : await BuildDtoAsync(project);
    }

    public async Task<ProjectDto> CreateAsync(CreateProjectRequest request)
    {
        var project = MapCreate(request);
        await _repo.AddAsync(project);
        return await BuildDtoAsync(project);
    }

    public async Task<bool> UpdateAsync(int id, UpdateProjectRequest request)
    {
        if (!await _repo.ExistsAsync(id)) return false;

        var project = MapUpdate(request);
        project.Id = id;
        await _repo.UpdateAsync(project);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (!await _repo.ExistsAsync(id)) return false;
        await _repo.DeleteAsync(id);
        return true;
    }

    public async Task<(bool success, string error)> AssignEmployeeAsync(
        int projectId, AssignEmployeeRequest request)
    {
        if (!await _repo.ExistsAsync(projectId))
            return (false, "Project not found.");

        if (!await _employeeClient.EmployeeExistsAsync(request.EmployeeId))
            return (false, $"Employee {request.EmployeeId} not found in EmployeeService.");

        if (await _repo.IsEmployeeAssignedAsync(projectId, request.EmployeeId))
            return (false, "Employee is already assigned to this project.");

        await _repo.AssignEmployeeAsync(new ProjectEmployee
        {
            ProjectId  = projectId,
            EmployeeId = request.EmployeeId,
            Role       = request.Role
        });
        return (true, string.Empty);
    }

    public async Task<bool> RemoveEmployeeAsync(int projectId, int employeeId)
    {
        if (!await _repo.IsEmployeeAssignedAsync(projectId, employeeId)) return false;
        await _repo.RemoveEmployeeAsync(projectId, employeeId);
        return true;
    }

    private async Task<ProjectDto> BuildDtoAsync(Project project)
    {
        var memberTasks = project.Team.Select(async pe =>
        {
            var emp = await _employeeClient.GetEmployeeAsync(pe.EmployeeId);
            return new TeamMemberDto
            {
                EmployeeId   = pe.EmployeeId,
                EmployeeName = emp?.FullName ?? $"Employee #{pe.EmployeeId}",
                Role         = pe.Role
            };
        });

        return new ProjectDto
        {
            Id          = project.Id,
            Name        = project.Name,
            Description = project.Description,
            Status      = project.Status.ToString(),
            Priority    = project.Priority.ToString(),
            StartDate   = project.StartDate,
            EndDate     = project.EndDate,
            Budget      = project.Budget,
            ClientName  = project.ClientName,
            Team        = await Task.WhenAll(memberTasks)
        };
    }

    private static Project MapCreate(CreateProjectRequest r) => new()
    {
        Name        = r.Name,
        Description = r.Description,
        Status      = r.Status,
        Priority    = r.Priority,
        StartDate   = r.StartDate,
        EndDate     = r.EndDate,
        Budget      = r.Budget,
        ClientName  = r.ClientName
    };

    private static Project MapUpdate(UpdateProjectRequest r) => new()
    {
        Name        = r.Name,
        Description = r.Description,
        Status      = r.Status,
        Priority    = r.Priority,
        StartDate   = r.StartDate,
        EndDate     = r.EndDate,
        Budget      = r.Budget,
        ClientName  = r.ClientName
    };
}
