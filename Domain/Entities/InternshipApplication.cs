using InternshipPortal.Api.Domain.Enums;

namespace InternshipPortal.Api.Domain.Entities;

public sealed class InternshipApplication : AuditableEntity
{
    public Guid InternshipId { get; set; }
    public Internship Internship { get; set; } = null!;

    public Guid StudentProfileId { get; set; }
    public StudentProfile StudentProfile { get; set; } = null!;

    public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
    public Guid? ReviewedByUserId { get; set; }
    public ApplicationUser? ReviewedBy { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? ReviewRemarks { get; set; }
    public string? RejectionReason { get; set; }
}