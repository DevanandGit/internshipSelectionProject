using InternshipPortal.Api.Domain.Enums;

namespace InternshipPortal.Api.Domain.Entities;

public sealed class InternshipEligibilityCriteria : AuditableEntity
{
    public Guid InternshipId { get; set; }
    public Internship Internship { get; set; } = null!;

    public decimal? MinimumCgpa { get; set; }
    public int? MaximumBacklogs { get; set; }
    public string? AllowedDepartments { get; set; }
    public string? AllowedCourses { get; set; }
    public UserRole RequiredRole { get; set; } = UserRole.Student;
    public bool RequiresEmailVerification { get; set; } = true;
    public bool IsActive { get; set; } = true;
}