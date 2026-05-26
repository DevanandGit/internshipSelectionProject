using InternshipPortal.Api.Contracts;
using InternshipPortal.Api.Data;
using InternshipPortal.Api.Domain.Entities;
using InternshipPortal.Api.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternshipPortal.Api.Controllers;

[ApiController]
[Route("api/internships")]
public sealed class InternshipsController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<InternshipListItemResponse>>> GetAll()
    {
        var now = DateTime.UtcNow;
        var internships = await DbContext.Internships
            .Include(internship => internship.Company)
            .Include(internship => internship.Criteria)
            .Where(internship => internship.IsActive && internship.ApplicationEndAt >= now)
            .OrderByDescending(internship => internship.CreatedAt)
            .Select(internship => new InternshipListItemResponse(
                internship.Id,
                internship.CompanyId,
                internship.Company.Name,
                internship.Title,
                internship.Description,
                internship.Location,
                internship.Stipend,
                internship.MaxOpenings,
                internship.ApplicationStartAt,
                internship.ApplicationEndAt,
                internship.IsActive,
                internship.Criteria != null ? internship.Criteria.MinimumCgpa : null,
                internship.Criteria != null ? internship.Criteria.MaximumBacklogs : null))
            .ToListAsync();

        return Ok(internships);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<InternshipDetailResponse>> GetById(Guid id)
    {
        var internship = await DbContext.Internships
            .Include(value => value.Company)
            .Include(value => value.Criteria)
            .Include(value => value.Materials)
            .FirstOrDefaultAsync(value => value.Id == id);

        if (internship is null)
        {
            return NotFound();
        }

        return Ok(ToDetailResponse(internship));
    }

    [HttpGet("eligible")]
    public async Task<ActionResult<IReadOnlyList<InternshipListItemResponse>>> GetEligibleForCurrentStudent()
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

        var filtered = internships
            .Where(internship => IsEligible(internship, profile, currentUser!.IsEmailVerified))
            .Select(internship => new InternshipListItemResponse(
                internship.Id,
                internship.CompanyId,
                internship.Company.Name,
                internship.Title,
                internship.Description,
                internship.Location,
                internship.Stipend,
                internship.MaxOpenings,
                internship.ApplicationStartAt,
                internship.ApplicationEndAt,
                internship.IsActive,
                internship.Criteria?.MinimumCgpa,
                internship.Criteria?.MaximumBacklogs))
            .ToList();

        return Ok(filtered);
    }

    [HttpPost]
    public async Task<ActionResult<InternshipDetailResponse>> Create(CreateInternshipRequest request)
    {
        var companyExists = await DbContext.Companies.AnyAsync(company => company.Id == request.CompanyId);
        if (!companyExists)
        {
            return BadRequest("Invalid company.");
        }

        var internship = new Internship
        {
            CompanyId = request.CompanyId,
            Title = request.Title,
            Description = request.Description,
            Location = request.Location,
            Stipend = request.Stipend,
            MaxOpenings = request.MaxOpenings,
            ApplicationStartAt = request.ApplicationStartAt,
            ApplicationEndAt = request.ApplicationEndAt,
            IsActive = true,
            Criteria = new InternshipEligibilityCriteria
            {
                MinimumCgpa = request.Criteria.MinimumCgpa,
                MaximumBacklogs = request.Criteria.MaximumBacklogs,
                AllowedDepartments = request.Criteria.AllowedDepartments,
                AllowedCourses = request.Criteria.AllowedCourses,
                RequiredRole = request.Criteria.RequiredRole,
                RequiresEmailVerification = request.Criteria.RequiresEmailVerification,
                IsActive = true
            }
        };

        DbContext.Internships.Add(internship);
        await DbContext.SaveChangesAsync();

        await DbContext.Entry(internship).Reference(value => value.Company).LoadAsync();
        await DbContext.Entry(internship).Reference(value => value.Criteria).LoadAsync();

        return Ok(ToDetailResponse(internship));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<InternshipDetailResponse>> Update(Guid id, UpdateInternshipRequest request)
    {
        var internship = await DbContext.Internships.Include(value => value.Criteria).Include(value => value.Company).Include(value => value.Materials).FirstOrDefaultAsync(value => value.Id == id);
        if (internship is null)
        {
            return NotFound();
        }

        internship.Title = request.Title;
        internship.Description = request.Description;
        internship.Location = request.Location;
        internship.Stipend = request.Stipend;
        internship.MaxOpenings = request.MaxOpenings;
        internship.ApplicationStartAt = request.ApplicationStartAt;
        internship.ApplicationEndAt = request.ApplicationEndAt;
        internship.IsActive = request.IsActive;
        internship.Criteria ??= new InternshipEligibilityCriteria { InternshipId = internship.Id };
        internship.Criteria.MinimumCgpa = request.Criteria.MinimumCgpa;
        internship.Criteria.MaximumBacklogs = request.Criteria.MaximumBacklogs;
        internship.Criteria.AllowedDepartments = request.Criteria.AllowedDepartments;
        internship.Criteria.AllowedCourses = request.Criteria.AllowedCourses;
        internship.Criteria.RequiredRole = request.Criteria.RequiredRole;
        internship.Criteria.RequiresEmailVerification = request.Criteria.RequiresEmailVerification;
        internship.Criteria.IsActive = true;

        await DbContext.SaveChangesAsync();
        return Ok(ToDetailResponse(internship));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var internship = await DbContext.Internships.FirstOrDefaultAsync(value => value.Id == id);
        if (internship is null)
        {
            return NotFound();
        }

        DbContext.Internships.Remove(internship);
        await DbContext.SaveChangesAsync();
        return NoContent();
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<InternshipDetailResponse>> UpdateStatus(Guid id, InternshipStatusRequest request)
    {
        var internship = await DbContext.Internships.Include(value => value.Criteria).Include(value => value.Company).Include(value => value.Materials).FirstOrDefaultAsync(value => value.Id == id);
        if (internship is null)
        {
            return NotFound();
        }

        internship.IsActive = request.IsActive;
        await DbContext.SaveChangesAsync();
        return Ok(ToDetailResponse(internship));
    }

    [HttpGet("{id:guid}/materials")]
    public async Task<ActionResult<IReadOnlyList<MaterialResponse>>> GetMaterials(Guid id)
    {
        var materials = await DbContext.InternshipMaterials
            .Include(material => material.UploadedBy)
            .Where(material => material.InternshipId == id)
            .OrderByDescending(material => material.CreatedAt)
            .Select(material => new MaterialResponse(
                material.Id,
                material.InternshipId,
                material.Title,
                material.FileUrl,
                material.MaterialType,
                material.IsVisibleToStudents,
                material.UploadedByUserId,
                material.UploadedBy.FullName,
                material.CreatedAt))
            .ToListAsync();

        return Ok(materials);
    }

    [HttpPost("{id:guid}/apply")]
    public async Task<ActionResult<ApplicationResponse>> Apply(Guid id, ApplyInternshipRequest request)
    {
        var currentUser = await GetCurrentUserAsync();
        var profile = currentUser?.StudentProfile;
        if (profile is null)
        {
            return NotFound("Student profile not found.");
        }

        var internship = await DbContext.Internships.Include(value => value.Criteria).Include(value => value.Company).FirstOrDefaultAsync(value => value.Id == id);
        if (internship is null)
        {
            return NotFound();
        }

        if (!IsEligible(internship, profile, currentUser!.IsEmailVerified))
        {
            return BadRequest("Student is not eligible for this internship.");
        }

        var alreadyApplied = await DbContext.InternshipApplications.AnyAsync(application => application.InternshipId == id && application.StudentProfileId == profile.Id);
        if (alreadyApplied)
        {
            return Conflict("You already applied for this internship.");
        }

        var application = new InternshipApplication
        {
            InternshipId = id,
            StudentProfileId = profile.Id,
            AppliedAt = DateTime.UtcNow,
            Status = ApplicationStatus.Pending,
            ReviewRemarks = request.CoverLetter
        };

        DbContext.InternshipApplications.Add(application);
        await DbContext.SaveChangesAsync();

        return Ok(new ApplicationResponse(
            application.Id,
            internship.Id,
            internship.Title,
            profile.Id,
            currentUser.FullName,
            currentUser.Email,
            application.Status,
            application.AppliedAt,
            application.ReviewedAt,
            application.ReviewRemarks,
            application.RejectionReason));
    }

    private static bool IsEligible(Internship internship, StudentProfile profile, bool emailVerified)
    {
        var criteria = internship.Criteria;
        var now = DateTime.UtcNow;

        if (!internship.IsActive || internship.ApplicationStartAt > now || internship.ApplicationEndAt < now)
        {
            return false;
        }

        if (criteria is null)
        {
            return true;
        }

        if (criteria.RequiresEmailVerification && !emailVerified)
        {
            return false;
        }

        if (criteria.MinimumCgpa.HasValue && profile.Cgpa < criteria.MinimumCgpa.Value)
        {
            return false;
        }

        if (criteria.MaximumBacklogs.HasValue && profile.BacklogCount > criteria.MaximumBacklogs.Value)
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(criteria.AllowedDepartments) && !Matches(criteria.AllowedDepartments, profile.Department))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(criteria.AllowedCourses) && !Matches(criteria.AllowedCourses, profile.CourseName))
        {
            return false;
        }

        return true;
    }

    private static bool Matches(string csvValues, string value)
    {
        var allowed = csvValues.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return allowed.Any(item => string.Equals(item, value, StringComparison.OrdinalIgnoreCase));
    }

    private static InternshipDetailResponse ToDetailResponse(Internship internship)
        => new(
            internship.Id,
            internship.CompanyId,
            internship.Company.Name,
            internship.Title,
            internship.Description,
            internship.Location,
            internship.Stipend,
            internship.MaxOpenings,
            internship.ApplicationStartAt,
            internship.ApplicationEndAt,
            internship.IsActive,
            internship.Criteria?.MinimumCgpa,
            internship.Criteria?.MaximumBacklogs,
            internship.Criteria?.AllowedDepartments,
            internship.Criteria?.AllowedCourses,
            internship.Criteria?.RequiredRole ?? UserRole.Student,
            internship.Criteria?.RequiresEmailVerification ?? true,
            internship.Materials
                .OrderByDescending(material => material.CreatedAt)
                .Select(material => new MaterialResponse(
                    material.Id,
                    material.InternshipId,
                    material.Title,
                    material.FileUrl,
                    material.MaterialType,
                    material.IsVisibleToStudents,
                    material.UploadedByUserId,
                    material.UploadedBy?.FullName ?? string.Empty,
                    material.CreatedAt))
                .ToList());
}
