using InternshipPortal.Api.Domain.Enums;

namespace InternshipPortal.Api.Domain.Entities;

public sealed class EmailVerificationOtp : AuditableEntity
{
    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;

    public string CodeHash { get; set; } = string.Empty;
    public OtpPurpose Purpose { get; set; } = OtpPurpose.EmailVerification;
    public DateTime ExpiresAt { get; set; }
    public DateTime? VerifiedAt { get; set; }
    public int AttemptCount { get; set; }
    public string SentToEmail { get; set; } = string.Empty;
}