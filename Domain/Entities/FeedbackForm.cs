namespace InternshipPortal.Api.Domain.Entities;

public sealed class FeedbackForm : AuditableEntity
{
    public Guid InternshipId { get; set; }
    public Internship Internship { get; set; } = null!;

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsOpen { get; set; }
    public DateTime? OpenedAt { get; set; }
    public DateTime? ClosedAt { get; set; }

    public ICollection<FeedbackResponse> Responses { get; set; } = new List<FeedbackResponse>();
}