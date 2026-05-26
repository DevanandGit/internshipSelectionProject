using InternshipPortal.Api.Contracts;
using InternshipPortal.Api.Data;
using InternshipPortal.Api.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternshipPortal.Api.Controllers;

[ApiController]
[Route("api/colleges")]
public sealed class CollegesController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<College>>> GetAll()
        => Ok(await DbContext.Colleges.OrderBy(college => college.Name).ToListAsync());

    [HttpPost]
    public async Task<ActionResult<College>> Create(CreateCollegeRequest request)
    {
        var college = new College
        {
            Name = request.Name,
            City = request.City,
            State = request.State
        };

        DbContext.Colleges.Add(college);
        await DbContext.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { id = college.Id }, college);
    }
}
