using InternshipPortal.Api.Contracts;
using InternshipPortal.Api.Data;
using InternshipPortal.Api.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternshipPortal.Api.Controllers;

[ApiController]
[Route("api/admin")]
public sealed class AdminController : ApiControllerBase
{
    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardResponse>> Dashboard()
    {
        var totalUsers = await DbContext.Users.CountAsync();
        var totalStudents = await DbContext.StudentProfiles.CountAsync();
        var totalCompanies = await DbContext.Companies.CountAsync();
        var totalInternships = await DbContext.Internships.CountAsync();
        var openInternships = await DbContext.Internships.CountAsync(internship => internship.IsActive && internship.ApplicationEndAt >= DateTime.UtcNow);
        var pendingApplications = await DbContext.InternshipApplications.CountAsync(application => application.Status == ApplicationStatus.Pending);
        var acceptedApplications = await DbContext.InternshipApplications.CountAsync(application => application.Status == ApplicationStatus.Accepted);
        var rejectedApplications = await DbContext.InternshipApplications.CountAsync(application => application.Status == ApplicationStatus.Rejected);
        var openFeedbackForms = await DbContext.FeedbackForms.CountAsync(form => form.IsOpen);

        return Ok(new DashboardResponse(totalUsers, totalStudents, totalCompanies, totalInternships, openInternships, pendingApplications, acceptedApplications, rejectedApplications, openFeedbackForms));
    }

    [HttpGet("users")]
    public async Task<IActionResult> Users() => Ok(await DbContext.Users.Include(user => user.Company).Include(user => user.StudentProfile).ToListAsync());

    [HttpGet("companies")]
    public async Task<IActionResult> Companies() => Ok(await DbContext.Companies.ToListAsync());

    [HttpGet("internships")]
    public async Task<IActionResult> Internships() => Ok(await DbContext.Internships.Include(internship => internship.Company).Include(internship => internship.Criteria).ToListAsync());

    [HttpGet("applications")]
    public async Task<IActionResult> Applications() => Ok(await DbContext.InternshipApplications.Include(application => application.Internship).Include(application => application.StudentProfile).ThenInclude(profile => profile.User).ToListAsync());

    [HttpGet("feedback-responses")]
    public async Task<IActionResult> FeedbackResponses() => Ok(await DbContext.FeedbackResponses.Include(response => response.FeedbackForm).Include(response => response.StudentProfile).ThenInclude(profile => profile.User).ToListAsync());
}
