namespace InternshipPortal.Api.Domain.Entities;

public sealed class College : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string? City { get; set; }
    public string? State { get; set; }

    public ICollection<StudentProfile> StudentProfiles { get; set; } = new List<StudentProfile>();
}