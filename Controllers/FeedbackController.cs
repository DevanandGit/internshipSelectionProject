using InternshipPortal.Api.Contracts;
using InternshipPortal.Api.Data;
using InternshipPortal.Api.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternshipPortal.Api.Controllers;

[ApiController]
[Route("api/feedback-forms")]
public sealed class FeedbackController : ApiControllerBase
{
    [HttpPost("internships/{internshipId:guid}")]
    public async Task<ActionResult<FeedbackFormResponse>> CreateForm(Guid internshipId, CreateFeedbackFormRequest request)
    {
        var internship = await DbContext.Internships.FirstOrDefaultAsync(value => value.Id == internshipId);
        if (internship is null)
        {
            return NotFound("Internship not found.");
        }

        var form = new FeedbackForm
        {
            InternshipId = internshipId,
            Title = request.Title,
            Description = request.Description,
            IsOpen = false
        };

        DbContext.FeedbackForms.Add(form);
        await DbContext.SaveChangesAsync();

        return Ok(new FeedbackFormResponse(form.Id, internship.Id, internship.Title, form.Title, form.Description, form.IsOpen, form.OpenedAt, form.ClosedAt));
    }

    [HttpPatch("{id:guid}/open")]
    public async Task<ActionResult<FeedbackFormResponse>> Open(Guid id)
    {
        var form = await DbContext.FeedbackForms.Include(value => value.Internship).FirstOrDefaultAsync(value => value.Id == id);
        if (form is null)
        {
            return NotFound();
        }

        form.IsOpen = true;
        form.OpenedAt = DateTime.UtcNow;
        form.ClosedAt = null;
        await DbContext.SaveChangesAsync();

        return Ok(new FeedbackFormResponse(form.Id, form.InternshipId, form.Internship.Title, form.Title, form.Description, form.IsOpen, form.OpenedAt, form.ClosedAt));
    }

    [HttpPatch("{id:guid}/close")]
    public async Task<ActionResult<FeedbackFormResponse>> Close(Guid id)
    {
        var form = await DbContext.FeedbackForms.Include(value => value.Internship).FirstOrDefaultAsync(value => value.Id == id);
        if (form is null)
        {
            return NotFound();
        }

        form.IsOpen = false;
        form.ClosedAt = DateTime.UtcNow;
        await DbContext.SaveChangesAsync();

        return Ok(new FeedbackFormResponse(form.Id, form.InternshipId, form.Internship.Title, form.Title, form.Description, form.IsOpen, form.OpenedAt, form.ClosedAt));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<FeedbackFormResponse>> GetById(Guid id)
    {
        var form = await DbContext.FeedbackForms.Include(value => value.Internship).FirstOrDefaultAsync(value => value.Id == id);
        if (form is null)
        {
            return NotFound();
        }

        return Ok(new FeedbackFormResponse(form.Id, form.InternshipId, form.Internship.Title, form.Title, form.Description, form.IsOpen, form.OpenedAt, form.ClosedAt));
    }

    [HttpPost("{id:guid}/responses")]
    public async Task<ActionResult<FeedbackSubmissionResponse>> Submit(Guid id, SubmitFeedbackRequest request)
    {
        var currentUser = await GetCurrentUserAsync();
        var profile = currentUser?.StudentProfile;
        if (profile is null)
        {
            return NotFound("Student profile not found.");
        }

        var form = await DbContext.FeedbackForms.FirstOrDefaultAsync(value => value.Id == id);
        if (form is null)
        {
            return NotFound();
        }

        if (!form.IsOpen)
        {
            return BadRequest("Feedback form is closed.");
        }

        var alreadySubmitted = await DbContext.FeedbackResponses.AnyAsync(response => response.FeedbackFormId == id && response.StudentProfileId == profile.Id);
        if (alreadySubmitted)
        {
            return Conflict("Feedback already submitted.");
        }

        var response = new FeedbackResponse
        {
            FeedbackFormId = id,
            StudentProfileId = profile.Id,
            Rating = request.Rating,
            Comments = request.Comments,
            SubmittedAt = DateTime.UtcNow
        };

        DbContext.FeedbackResponses.Add(response);
        await DbContext.SaveChangesAsync();

        return Ok(new FeedbackSubmissionResponse(response.Id, response.FeedbackFormId, response.StudentProfileId, response.Rating, response.Comments, response.SubmittedAt));
    }

    [HttpGet("{id:guid}/responses")]
    public async Task<ActionResult<IReadOnlyList<FeedbackSubmissionResponse>>> GetResponses(Guid id)
    {
        var responses = await DbContext.FeedbackResponses
            .Where(response => response.FeedbackFormId == id)
            .OrderByDescending(response => response.SubmittedAt)
            .Select(response => new FeedbackSubmissionResponse(
                response.Id,
                response.FeedbackFormId,
                response.StudentProfileId,
                response.Rating,
                response.Comments,
                response.SubmittedAt))
            .ToListAsync();

        return Ok(responses);
    }
}
