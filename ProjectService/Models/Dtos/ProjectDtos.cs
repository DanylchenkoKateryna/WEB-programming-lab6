using System.ComponentModel.DataAnnotations;

namespace ProjectService.Models.Dtos;

// ── Responses ────────────────────────────────────────────────

public record ProjectDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string Priority { get; init; } = string.Empty;
    public DateTime StartDate { get; init; }
    public DateTime? EndDate { get; init; }
    public decimal Budget { get; init; }
    public string? ClientName { get; init; }
    public IEnumerable<TeamMemberDto> Team { get; init; } = [];
}

public record TeamMemberDto
{
    public int EmployeeId { get; init; }
    public string EmployeeName { get; init; } = string.Empty;
    public string Role { get; init; } = string.Empty;
}

// ── Requests ─────────────────────────────────────────────────

public class CreateProjectRequest
{
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public Models.ProjectStatus Status { get; set; } = Models.ProjectStatus.Planning;

    public Models.ProjectPriority Priority { get; set; } = Models.ProjectPriority.Medium;

    [Range(0, 100_000_000)]
    public decimal Budget { get; set; }

    [StringLength(100)]
    public string? ClientName { get; set; }
}

public class UpdateProjectRequest
{
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public Models.ProjectStatus Status { get; set; } = Models.ProjectStatus.Planning;

    public Models.ProjectPriority Priority { get; set; } = Models.ProjectPriority.Medium;

    [Range(0, 100_000_000)]
    public decimal Budget { get; set; }

    [StringLength(100)]
    public string? ClientName { get; set; }
}

public class AssignEmployeeRequest
{
    [Required]
    public int EmployeeId { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Role { get; set; } = string.Empty;
}
