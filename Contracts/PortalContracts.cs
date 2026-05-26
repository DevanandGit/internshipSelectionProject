using InternshipPortal.Api.Domain.Enums;

namespace InternshipPortal.Api.Contracts;

public sealed record AuthResponse(Guid UserId, string FullName, string Email, UserRole Role, string AccessToken);

public sealed record OtpResponse(string Message, string? OtpCode = null);

public sealed record RegisterStudentRequest(
    string FullName,
    string Email,
    string Password,
    Guid CollegeId,
    string RegistrationNumber,
    string Department,
    string CourseName,
    int PassingYear,
    decimal Cgpa,
    int BacklogCount,
    string? ResumeUrl);

public sealed record RegisterCompanyRequest(
    string CompanyName,
    string? Website,
    string? ContactEmail,
    string? ContactPersonName,
    string FullName,
    string Email,
    string Password);

public sealed record LoginRequest(string Email, string Password);

public sealed record SendOtpRequest(string Email, OtpPurpose Purpose = OtpPurpose.EmailVerification);

public sealed record VerifyOtpRequest(string Email, string Code, OtpPurpose Purpose = OtpPurpose.EmailVerification);

public sealed record ForgotPasswordRequest(string Email);

public sealed record ResetPasswordRequest(string Email, string Code, string NewPassword);

public sealed record UpdateStudentProfileRequest(
    string FullName,
    Guid CollegeId,
    string RegistrationNumber,
    string Department,
    string CourseName,
    int PassingYear,
    decimal Cgpa,
    int BacklogCount,
    string? ResumeUrl);

public sealed record ResumeRequest(string ResumeUrl);

public sealed record StudentMeResponse(
    Guid UserId,
    string FullName,
    string Email,
    bool IsEmailVerified,
    Guid ProfileId,
    Guid CollegeId,
    string CollegeName,
    string RegistrationNumber,
    string Department,
    string CourseName,
    int PassingYear,
    decimal Cgpa,
    int BacklogCount,
    string? ResumeUrl,
    bool IsProfileComplete);

public sealed record StudentApplicationItemResponse(
    Guid ApplicationId,
    Guid InternshipId,
    string InternshipTitle,
    ApplicationStatus Status,
    DateTime AppliedAt,
    DateTime? ReviewedAt,
    string? ReviewRemarks,
    string? RejectionReason);

public sealed record StudentEligibilityResponse(
    Guid InternshipId,
    string Title,
    string CompanyName,
    DateTime ApplicationEndAt,
    bool IsEligible,
    string? Reason);

public sealed record InternshipCriteriaRequest(
    decimal? MinimumCgpa,
    int? MaximumBacklogs,
    string? AllowedDepartments,
    string? AllowedCourses,
    UserRole RequiredRole,
    bool RequiresEmailVerification);

public sealed record CreateInternshipRequest(
    Guid CompanyId,
    string Title,
    string Description,
    string? Location,
    string? Stipend,
    int MaxOpenings,
    DateTime ApplicationStartAt,
    DateTime ApplicationEndAt,
    InternshipCriteriaRequest Criteria);

public sealed record UpdateInternshipRequest(
    string Title,
    string Description,
    string? Location,
    string? Stipend,
    int MaxOpenings,
    DateTime ApplicationStartAt,
    DateTime ApplicationEndAt,
    bool IsActive,
    InternshipCriteriaRequest Criteria);

public sealed record InternshipStatusRequest(bool IsActive);

public sealed record InternshipListItemResponse(
    Guid Id,
    Guid CompanyId,
    string CompanyName,
    string Title,
    string Description,
    string? Location,
    string? Stipend,
    int MaxOpenings,
    DateTime ApplicationStartAt,
    DateTime ApplicationEndAt,
    bool IsActive,
    decimal? MinimumCgpa,
    int? MaximumBacklogs);

public sealed record InternshipDetailResponse(
    Guid Id,
    Guid CompanyId,
    string CompanyName,
    string Title,
    string Description,
    string? Location,
    string? Stipend,
    int MaxOpenings,
    DateTime ApplicationStartAt,
    DateTime ApplicationEndAt,
    bool IsActive,
    decimal? MinimumCgpa,
    int? MaximumBacklogs,
    string? AllowedDepartments,
    string? AllowedCourses,
    UserRole RequiredRole,
    bool RequiresEmailVerification,
    IReadOnlyList<MaterialResponse> Materials);

public sealed record ApplyInternshipRequest(string? CoverLetter);

public sealed record ReviewApplicationRequest(ApplicationStatus Status, string? ReviewRemarks, string? RejectionReason);

public sealed record ApplicationResponse(
    Guid Id,
    Guid InternshipId,
    string InternshipTitle,
    Guid StudentProfileId,
    string StudentName,
    string StudentEmail,
    ApplicationStatus Status,
    DateTime AppliedAt,
    DateTime? ReviewedAt,
    string? ReviewRemarks,
    string? RejectionReason);

public sealed record CreateMaterialRequest(string Title, string FileUrl, MaterialType MaterialType, bool IsVisibleToStudents);

public sealed record MaterialResponse(
    Guid Id,
    Guid InternshipId,
    string Title,
    string FileUrl,
    MaterialType MaterialType,
    bool IsVisibleToStudents,
    Guid UploadedByUserId,
    string UploadedByName,
    DateTime CreatedAt);

public sealed record CreateFeedbackFormRequest(string Title, string? Description);

public sealed record FeedbackFormResponse(
    Guid Id,
    Guid InternshipId,
    string InternshipTitle,
    string Title,
    string? Description,
    bool IsOpen,
    DateTime? OpenedAt,
    DateTime? ClosedAt);

public sealed record SubmitFeedbackRequest(int Rating, string Comments);

public sealed record FeedbackSubmissionResponse(
    Guid Id,
    Guid FeedbackFormId,
    Guid StudentProfileId,
    int Rating,
    string Comments,
    DateTime SubmittedAt);

public sealed record DashboardResponse(
    int TotalUsers,
    int TotalStudents,
    int TotalCompanies,
    int TotalInternships,
    int OpenInternships,
    int PendingApplications,
    int AcceptedApplications,
    int RejectedApplications,
    int OpenFeedbackForms);

public sealed record CreateCompanyRequest(
    string Name,
    string? Website,
    string? ContactEmail,
    string? ContactPersonName,
    string? Description);

public sealed record CreateCollegeRequest(string Name, string? City, string? State);
