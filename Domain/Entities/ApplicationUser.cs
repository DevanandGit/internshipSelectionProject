using InternshipPortal.Api.Domain.Enums;

namespace InternshipPortal.Api.Domain.Entities;

public sealed class ApplicationUser : AuditableEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsEmailVerified { get; set; }
    public DateTime? LastLoginAt { get; set; }

    public Guid? CompanyId { get; set; }
    public Company? Company { get; set; }
    public StudentProfile? StudentProfile { get; set; }
    public ICollection<EmailVerificationOtp> EmailVerificationOtps { get; set; } = new List<EmailVerificationOtp>();
    public ICollection<InternshipApplication> ReviewedApplications { get; set; } = new List<InternshipApplication>();
    public ICollection<InternshipMaterial> UploadedMaterials { get; set; } = new List<InternshipMaterial>();
}