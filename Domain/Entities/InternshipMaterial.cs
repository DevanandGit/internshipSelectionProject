using InternshipPortal.Api.Domain.Enums;

namespace InternshipPortal.Api.Domain.Entities;

public sealed class InternshipMaterial : AuditableEntity
{
    public Guid InternshipId { get; set; }
    public Internship Internship { get; set; } = null!;

    public string Title { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public MaterialType MaterialType { get; set; } = MaterialType.Pdf;
    public bool IsVisibleToStudents { get; set; } = true;
    public Guid UploadedByUserId { get; set; }
    public ApplicationUser UploadedBy { get; set; } = null!;
}