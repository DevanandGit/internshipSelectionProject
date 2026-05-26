namespace InternshipPortal.Api.Domain.Entities;

public sealed class Internship : AuditableEntity
{
    public Guid CompanyId { get; set; }
    public Company Company { get; set; } = null!;

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string? Stipend { get; set; }
    public int MaxOpenings { get; set; }
    public DateTime ApplicationStartAt { get; set; }
    public DateTime ApplicationEndAt { get; set; }
    public bool IsActive { get; set; } = true;

    public InternshipEligibilityCriteria? Criteria { get; set; }
    public ICollection<InternshipApplication> Applications { get; set; } = new List<InternshipApplication>();
    public ICollection<InternshipMaterial> Materials { get; set; } = new List<InternshipMaterial>();
    public ICollection<FeedbackForm> FeedbackForms { get; set; } = new List<FeedbackForm>();
}