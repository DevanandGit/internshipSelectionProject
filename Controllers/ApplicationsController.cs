using InternshipPortal.Api.Contracts;
using InternshipPortal.Api.Data;
using InternshipPortal.Api.Domain.Entities;
using InternshipPortal.Api.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternshipPortal.Api.Controllers;

[ApiController]
[Route("api/applications")]
public sealed class ApplicationsController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ApplicationResponse>>> GetAll()
    {
        var applications = await DbContext.InternshipApplications
            .Include(application => application.Internship)
            .Include(application => application.StudentProfile)
                .ThenInclude(profile => profile.User)
            .OrderByDescending(application => application.AppliedAt)
            .Select(application => new ApplicationResponse(
                application.Id,
                application.InternshipId,
                application.Internship.Title,
                application.StudentProfileId,
                application.StudentProfile.User.FullName,
                application.StudentProfile.User.Email,
                application.Status,
                application.AppliedAt,
                application.ReviewedAt,
                application.ReviewRemarks,
                application.RejectionReason))
            .ToListAsync();

        return Ok(applications);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApplicationResponse>> GetById(Guid id)
    {
        var application = await DbContext.InternshipApplications
            .Include(value => value.Internship)
            .Include(value => value.StudentProfile)
                .ThenInclude(profile => profile.User)
            .FirstOrDefaultAsync(value => value.Id == id);

        if (application is null)
        {
            return NotFound();
        }

        return Ok(ToResponse(application));
    }

    [HttpPatch("{id:guid}/review")]
    public async Task<ActionResult<ApplicationResponse>> Review(Guid id, ReviewApplicationRequest request)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null)
        {
            return BadRequest("Pass X-User-Id for a company or admin account.");
        }

        var application = await DbContext.InternshipApplications
            .Include(value => value.Internship)
            .Include(value => value.StudentProfile)
                .ThenInclude(profile => profile.User)
            .FirstOrDefaultAsync(value => value.Id == id);

        if (application is null)
        {
            return NotFound();
        }

        application.Status = request.Status;
        application.ReviewRemarks = request.ReviewRemarks;
        application.RejectionReason = request.RejectionReason;
        application.ReviewedAt = DateTime.UtcNow;
        application.ReviewedByUserId = currentUser.Id;

        await DbContext.SaveChangesAsync();
        return Ok(ToResponse(application));
    }

    [HttpPatch("{id:guid}/accept")]
    public Task<ActionResult<ApplicationResponse>> Accept(Guid id, ReviewApplicationRequest request)
        => Review(id, request with { Status = ApplicationStatus.Accepted });

    [HttpPatch("{id:guid}/reject")]
    public Task<ActionResult<ApplicationResponse>> Reject(Guid id, ReviewApplicationRequest request)
        => Review(id, request with { Status = ApplicationStatus.Rejected });

    private static ApplicationResponse ToResponse(InternshipApplication application)
        => new(
            application.Id,
            application.InternshipId,
            application.Internship.Title,
            application.StudentProfileId,
            application.StudentProfile.User.FullName,
            application.StudentProfile.User.Email,
            application.Status,
            application.AppliedAt,
            application.ReviewedAt,
            application.ReviewRemarks,
            application.RejectionReason);
}
