using InternshipPortal.Api.Data;
using InternshipPortal.Api.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternshipPortal.Api.Infrastructure;

public abstract class ApiControllerBase : ControllerBase
{
    protected InternshipPortalDbContext DbContext => HttpContext.RequestServices.GetRequiredService<InternshipPortalDbContext>();

    protected bool TryGetCurrentUserId(out Guid userId)
    {
        if (Request.Headers.TryGetValue("X-User-Id", out var values) && Guid.TryParse(values.FirstOrDefault(), out userId))
        {
            return true;
        }

        userId = Guid.Empty;
        return false;
    }

    protected async Task<ApplicationUser?> GetCurrentUserAsync()
    {
        if (!TryGetCurrentUserId(out var userId))
        {
            return null;
        }

        return await DbContext.Users
            .Include(user => user.StudentProfile)!
                .ThenInclude(profile => profile!.College)
            .Include(user => user.Company)
            .FirstOrDefaultAsync(user => user.Id == userId);
    }

    protected async Task<StudentProfile?> GetCurrentStudentProfileAsync()
    {
        var currentUser = await GetCurrentUserAsync();
        return currentUser?.StudentProfile;
    }
}
