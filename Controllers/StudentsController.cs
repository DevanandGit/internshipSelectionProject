using InternshipPortal.Api.Contracts;
using InternshipPortal.Api.Data;
using InternshipPortal.Api.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternshipPortal.Api.Controllers;

[ApiController]
[Route("api/students")]
public sealed class StudentsController : ApiControllerBase
{
    [HttpGet("me")]
    public async Task<ActionResult<StudentMeResponse>> GetMe()
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser?.StudentProfile is null)
        {
            return NotFound("Student profile not found. Pass X-User-Id for a student account.");
        }

        var profile = currentUser.StudentProfile;
        return Ok(new StudentMeResponse(
            currentUser.Id,
            currentUser.FullName,
            currentUser.Email,
            currentUser.IsEmailVerified,
            profile.Id,
            profile.CollegeId,
            profile.College.Name,
            profile.RegistrationNumber,
            profile.Department,
            profile.CourseName,
            profile.PassingYear,
            profile.Cgpa,
            profile.BacklogCount,
            profile.ResumeUrl,
            profile.IsProfileComplete));
    }

    [HttpPut("me")]
    public async Task<ActionResult<StudentMeResponse>> UpdateMe(UpdateStudentProfileRequest request)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser?.StudentProfile is null)
        {
            return NotFound("Student profile not found.");
        }

        var collegeExists = await DbContext.Colleges.AnyAsync(college => college.Id == request.CollegeId);
        if (!collegeExists)
        {
            return BadRequest("Invalid college.");
        }

        currentUser.FullName = request.FullName;
        currentUser.StudentProfile.CollegeId = request.CollegeId;
        currentUser.StudentProfile.RegistrationNumber = request.RegistrationNumber;
        currentUser.StudentProfile.Department = request.Department;
        currentUser.StudentProfile.CourseName = request.CourseName;
        currentUser.StudentProfile.PassingYear = request.PassingYear;
        currentUser.StudentProfile.Cgpa = request.Cgpa;
        currentUser.StudentProfile.BacklogCount = request.BacklogCount;
        currentUser.StudentProfile.ResumeUrl = request.ResumeUrl;
        currentUser.StudentProfile.IsProfileComplete = true;

        await DbContext.SaveChangesAsync();
        return await GetMe();
    }

    [HttpPost("me/resume")]
    public async Task<ActionResult<StudentMeResponse>> UploadResume(ResumeRequest request)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser?.StudentProfile is null)
        {
            return NotFound("Student profile not found.");
        }

        currentUser.StudentProfile.ResumeUrl = request.ResumeUrl;
        await DbContext.SaveChangesAsync();
        return await GetMe();
    }

    [HttpGet("me/applications")]
    public async Task<ActionResult<IReadOnlyList<StudentApplicationItemResponse>>> GetMyApplications()
    {
        var profile = await GetCurrentStudentProfileAsync();
        if (profile is null)
        {
            return NotFound("Student profile not found.");
        }

        var applications = await DbContext.InternshipApplications
            .Where(application => application.StudentProfileId == profile.Id)
            .Include(application => application.Internship)
            .OrderByDescending(application => application.AppliedAt)
            .Select(application => new StudentApplicationItemResponse(
                application.Id,
                application.InternshipId,
                application.Internship.Title,
                application.Status,
                application.AppliedAt,
                application.ReviewedAt,
                application.ReviewRemarks,
                application.RejectionReason))
            .ToListAsync();

        return Ok(applications);
    }

    [HttpGet("me/eligibility")]
    public async Task<ActionResult<IReadOnlyList<StudentEligibilityResponse>>> GetMyEligibility()
    {
        var currentUser = await GetCurrentUserAsync();
        var profile = currentUser?.StudentProfile;
        if (profile is null)
        {
            return NotFound("Student profile not found.");
        }

        var internships = await DbContext.Internships
            .Include(internship => internship.Company)
            .Include(internship => internship.Criteria)
            .Where(internship => internship.IsActive)
            .ToListAsync();

        var result = internships.Select(internship => EvaluateEligibility(internship, profile, currentUser!.IsEmailVerified)).ToList();
        return Ok(result);
    }

    private static StudentEligibilityResponse EvaluateEligibility(Internship internship, StudentProfile profile, bool emailVerified)
    {
        var criteria = internship.Criteria;
        var now = DateTime.UtcNow;

        var reasons = new List<string>();
        if (!internship.IsActive || internship.ApplicationStartAt > now || internship.ApplicationEndAt < now)
        {
            reasons.Add("Application window closed.");
        }

        if (criteria is not null)
        {
            if (criteria.RequiresEmailVerification && !emailVerified)
            {
                reasons.Add("Email not verified.");
            }

            if (criteria.MinimumCgpa.HasValue && profile.Cgpa < criteria.MinimumCgpa.Value)
            {
                reasons.Add($"Minimum CGPA {criteria.MinimumCgpa.Value} required.");
            }

            if (criteria.MaximumBacklogs.HasValue && profile.BacklogCount > criteria.MaximumBacklogs.Value)
            {
                reasons.Add($"Maximum backlogs allowed: {criteria.MaximumBacklogs.Value}.");
            }

            if (!string.IsNullOrWhiteSpace(criteria.AllowedDepartments) && !Matches(criteria.AllowedDepartments, profile.Department))
            {
                reasons.Add("Department not eligible.");
            }

            if (!string.IsNullOrWhiteSpace(criteria.AllowedCourses) && !Matches(criteria.AllowedCourses, profile.CourseName))
            {
                reasons.Add("Course not eligible.");
            }
        }

        return new StudentEligibilityResponse(
            internship.Id,
            internship.Title,
            internship.Company.Name,
            internship.ApplicationEndAt,
            reasons.Count == 0,
            reasons.Count == 0 ? null : string.Join(' ', reasons));
    }

    private static bool Matches(string csvValues, string value)
    {
        var allowed = csvValues.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return allowed.Any(item => string.Equals(item, value, StringComparison.OrdinalIgnoreCase));
    }
}
