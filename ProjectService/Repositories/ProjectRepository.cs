using Microsoft.EntityFrameworkCore;
using ProjectService.Data;
using ProjectService.Models;

namespace ProjectService.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly AppDbContext _db;

    public ProjectRepository(AppDbContext db) => _db = db;

    public async Task<IEnumerable<Project>> GetAllAsync() =>
        await _db.Projects.AsNoTracking().Include(p => p.Team).ToListAsync();

    public async Task<Project?> GetByIdAsync(int id) =>
        await _db.Projects.AsNoTracking().Include(p => p.Team)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task AddAsync(Project project)
    {
        _db.Projects.Add(project);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Project project)
    {
        _db.Projects.Update(project);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var project = await _db.Projects.FindAsync(id);
        if (project != null)
        {
            _db.Projects.Remove(project);
            await _db.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int id) =>
        await _db.Projects.AnyAsync(p => p.Id == id);

    public async Task<bool> IsEmployeeAssignedAsync(int projectId, int employeeId) =>
        await _db.ProjectEmployees.AnyAsync(pe =>
            pe.ProjectId == projectId && pe.EmployeeId == employeeId);

    public async Task AssignEmployeeAsync(ProjectEmployee entry)
    {
        _db.ProjectEmployees.Add(entry);
        await _db.SaveChangesAsync();
    }

    public async Task RemoveEmployeeAsync(int projectId, int employeeId)
    {
        var entry = await _db.ProjectEmployees
            .FirstOrDefaultAsync(pe => pe.ProjectId == projectId && pe.EmployeeId == employeeId);
        if (entry != null)
        {
            _db.ProjectEmployees.Remove(entry);
            await _db.SaveChangesAsync();
        }
    }
}
