namespace InternshipPortal.Api.Domain.Entities;

public sealed class StudentProfile : AuditableEntity
{
    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;

    public Guid CollegeId { get; set; }
    public College College { get; set; } = null!;

    public string RegistrationNumber { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public int PassingYear { get; set; }
    public decimal Cgpa { get; set; }
    public int BacklogCount { get; set; }
    public string? ResumeUrl { get; set; }
    public bool IsProfileComplete { get; set; }

    public ICollection<InternshipApplication> Applications { get; set; } = new List<InternshipApplication>();
    public ICollection<FeedbackResponse> FeedbackResponses { get; set; } = new List<FeedbackResponse>();
}