namespace InternshipPortal.Api.Domain.Entities;

public sealed class FeedbackResponse : AuditableEntity
{
    public Guid FeedbackFormId { get; set; }
    public FeedbackForm FeedbackForm { get; set; } = null!;

    public Guid StudentProfileId { get; set; }
    public StudentProfile StudentProfile { get; set; } = null!;

    public int Rating { get; set; }
    public string Comments { get; set; } = string.Empty;
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
}