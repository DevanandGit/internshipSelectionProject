using InternshipPortal.Api.Contracts;
using InternshipPortal.Api.Data;
using InternshipPortal.Api.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternshipPortal.Api.Controllers;

[ApiController]
[Route("api/materials")]
public sealed class MaterialsController : ApiControllerBase
{
    [HttpPost("internships/{internshipId:guid}")]
    public async Task<ActionResult<MaterialResponse>> Create(Guid internshipId, CreateMaterialRequest request)
    {
        var currentUser = await GetCurrentUserAsync();
        if (currentUser is null)
        {
            return BadRequest("Pass X-User-Id for an admin/company account.");
        }

        var internshipExists = await DbContext.Internships.AnyAsync(internship => internship.Id == internshipId);
        if (!internshipExists)
        {
            return NotFound("Internship not found.");
        }

        var material = new InternshipMaterial
        {
            InternshipId = internshipId,
            Title = request.Title,
            FileUrl = request.FileUrl,
            MaterialType = request.MaterialType,
            IsVisibleToStudents = request.IsVisibleToStudents,
            UploadedByUserId = currentUser.Id
        };

        DbContext.InternshipMaterials.Add(material);
        await DbContext.SaveChangesAsync();

        return Ok(new MaterialResponse(
            material.Id,
            material.InternshipId,
            material.Title,
            material.FileUrl,
            material.MaterialType,
            material.IsVisibleToStudents,
            material.UploadedByUserId,
            currentUser.FullName,
            material.CreatedAt));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var material = await DbContext.InternshipMaterials.FirstOrDefaultAsync(value => value.Id == id);
        if (material is null)
        {
            return NotFound();
        }

        DbContext.InternshipMaterials.Remove(material);
        await DbContext.SaveChangesAsync();
        return NoContent();
    }
}
