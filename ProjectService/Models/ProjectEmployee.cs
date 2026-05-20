namespace ProjectService.Models;

public class ProjectEmployee
{
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    public int EmployeeId { get; set; }

    public string Role { get; set; } = string.Empty;
}
