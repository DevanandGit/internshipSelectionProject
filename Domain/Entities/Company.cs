namespace InternshipPortal.Api.Domain.Entities;

public sealed class Company : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Website { get; set; }
    public string? ContactEmail { get; set; }
    public string? ContactPersonName { get; set; }
    public string? Description { get; set; }

    public ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
    public ICollection<Internship> Internships { get; set; } = new List<Internship>();
}