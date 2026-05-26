using InternshipPortal.Api.Contracts;
using InternshipPortal.Api.Data;
using InternshipPortal.Api.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternshipPortal.Api.Controllers;

[ApiController]
[Route("api/companies")]
public sealed class CompaniesController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Company>>> GetAll()
        => Ok(await DbContext.Companies.OrderBy(company => company.Name).ToListAsync());

    [HttpPost]
    public async Task<ActionResult<Company>> Create(CreateCompanyRequest request)
    {
        var company = new Company
        {
            Name = request.Name,
            Website = request.Website,
            ContactEmail = request.ContactEmail,
            ContactPersonName = request.ContactPersonName,
            Description = request.Description
        };

        DbContext.Companies.Add(company);
        await DbContext.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { id = company.Id }, company);
    }
}
