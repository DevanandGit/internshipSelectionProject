using InternshipPortal.Api.Data;
using InternshipPortal.Api.Domain.Entities;
using InternshipPortal.Api.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace InternshipPortal.Api.Infrastructure;

public static class DbSeeder
{
    public static async Task SeedAsync(InternshipPortalDbContext dbContext)
    {
        if (await dbContext.Users.AnyAsync())
        {
            return;
        }

        var college1 = new College
        {
            Name = "Global Institute of Technology",
            City = "Chennai",
            State = "Tamil Nadu"
        };

        var college2 = new College
        {
            Name = "National Engineering College",
            City = "Coimbatore",
            State = "Tamil Nadu"
        };

        var company1 = new Company
        {
            Name = "BrightCore Solutions",
            Website = "https://brightcore.example",
            ContactEmail = "hr@brightcore.example",
            ContactPersonName = "Anita Rao",
            Description = "Software services and product engineering company."
        };

        var company2 = new Company
        {
            Name = "NextWave Systems",
            Website = "https://nextwave.example",
            ContactEmail = "careers@nextwave.example",
            ContactPersonName = "Rahul Menon",
            Description = "IT consulting and internship provider."
        };

        var portalAdmin = new ApplicationUser
        {
            FullName = "Portal Admin",
            Email = "admin@portal.local",
            PasswordHash = PortalCrypto.HashPassword("Admin@123"),
            Role = UserRole.PortalAdmin,
            IsEmailVerified = true
        };

        var companyAdmin1 = new ApplicationUser
        {
            FullName = "Anita Rao",
            Email = "anita@brightcore.local",
            PasswordHash = PortalCrypto.HashPassword("Company@123"),
            Role = UserRole.CompanyAdmin,
            Company = company1,
            IsEmailVerified = true
        };

        var companyAdmin2 = new ApplicationUser
        {
            FullName = "Rahul Menon",
            Email = "rahul@nextwave.local",
            PasswordHash = PortalCrypto.HashPassword("Company@123"),
            Role = UserRole.CompanyAdmin,
            Company = company2,
            IsEmailVerified = true
        };

        var studentUser1 = new ApplicationUser
        {
            FullName = "Kavin Kumar",
            Email = "kavin@student.local",
            PasswordHash = PortalCrypto.HashPassword("Student@123"),
            Role = UserRole.Student,
            IsEmailVerified = true
        };

        var studentProfile1 = new StudentProfile
        {
            User = studentUser1,
            College = college1,
            RegistrationNumber = "GIT2026CSE001",
            Department = "CSE",
            CourseName = "B.E. Computer Science",
            PassingYear = 2026,
            Cgpa = 7.8m,
            BacklogCount = 0,
            ResumeUrl = "https://files.local/resumes/kavin.pdf",
            IsProfileComplete = true
        };

        var studentUser2 = new ApplicationUser
        {
            FullName = "Meera Iyer",
            Email = "meera@student.local",
            PasswordHash = PortalCrypto.HashPassword("Student@123"),
            Role = UserRole.Student,
            IsEmailVerified = false
        };

        var studentProfile2 = new StudentProfile
        {
            User = studentUser2,
            College = college2,
            RegistrationNumber = "NEC2026ECE014",
            Department = "ECE",
            CourseName = "B.E. Electronics and Communication",
            PassingYear = 2026,
            Cgpa = 7.1m,
            BacklogCount = 1,
            ResumeUrl = "https://files.local/resumes/meera.pdf",
            IsProfileComplete = true
        };

        var internship1 = new Internship
        {
            Company = company1,
            Title = "ASP.NET Core Developer Intern",
            Description = "Build and maintain internship portal features using ASP.NET Core and EF Core.",
            Location = "Remote",
            Stipend = "Rs. 12,000/month",
            MaxOpenings = 5,
            ApplicationStartAt = DateTime.UtcNow.AddDays(-3),
            ApplicationEndAt = DateTime.UtcNow.AddDays(14),
            IsActive = true,
            Criteria = new InternshipEligibilityCriteria
            {
                MinimumCgpa = 7.0m,
                MaximumBacklogs = 0,
                AllowedDepartments = "CSE,IT",
                AllowedCourses = "B.E. Computer Science,B.Tech Information Technology",
                RequiredRole = UserRole.Student,
                RequiresEmailVerification = true,
                IsActive = true
            }
        };

        var internship2 = new Internship
        {
            Company = company2,
            Title = "Full Stack Support Intern",
            Description = "Assist in bug fixing, API testing, and documentation.",
            Location = "Hybrid",
            Stipend = "Rs. 10,000/month",
            MaxOpenings = 3,
            ApplicationStartAt = DateTime.UtcNow.AddDays(-7),
            ApplicationEndAt = DateTime.UtcNow.AddDays(7),
            IsActive = true,
            Criteria = new InternshipEligibilityCriteria
            {
                MinimumCgpa = 6.8m,
                MaximumBacklogs = 1,
                AllowedDepartments = "CSE,ECE,IT",
                AllowedCourses = "B.E. Computer Science,B.E. Electronics and Communication,B.Tech Information Technology",
                RequiredRole = UserRole.Student,
                RequiresEmailVerification = false,
                IsActive = true
            }
        };

        var material1 = new InternshipMaterial
        {
            Internship = internship1,
            Title = "ASP.NET Core Basics",
            FileUrl = "https://files.local/materials/aspnet-core-basics.pdf",
            MaterialType = MaterialType.Pdf,
            IsVisibleToStudents = true,
            UploadedBy = companyAdmin1
        };

        var material2 = new InternshipMaterial
        {
            Internship = internship1,
            Title = "EF Core Cheat Sheet",
            FileUrl = "https://files.local/materials/ef-core-cheatsheet.pdf",
            MaterialType = MaterialType.Pdf,
            IsVisibleToStudents = true,
            UploadedBy = companyAdmin1
        };

        var feedbackForm = new FeedbackForm
        {
            Internship = internship1,
            Title = "Internship Experience Feedback",
            Description = "Collect your thoughts after the internship or selection process.",
            IsOpen = true,
            OpenedAt = DateTime.UtcNow.AddDays(-1)
        };

        var application1 = new InternshipApplication
        {
            Internship = internship1,
            StudentProfile = studentProfile1,
            Status = ApplicationStatus.Accepted,
            AppliedAt = DateTime.UtcNow.AddDays(-2),
            ReviewedBy = portalAdmin,
            ReviewedAt = DateTime.UtcNow.AddDays(-1),
            ReviewRemarks = "Strong academic profile and eligible.",
            RejectionReason = null
        };

        var application2 = new InternshipApplication
        {
            Internship = internship2,
            StudentProfile = studentProfile2,
            Status = ApplicationStatus.Pending,
            AppliedAt = DateTime.UtcNow.AddDays(-1),
            ReviewRemarks = "Awaiting review"
        };

        var feedbackResponse = new FeedbackResponse
        {
            FeedbackForm = feedbackForm,
            StudentProfile = studentProfile1,
            Rating = 5,
            Comments = "Good internship portal and smooth review flow.",
            SubmittedAt = DateTime.UtcNow
        };

        dbContext.AddRange(
            college1,
            college2,
            company1,
            company2,
            portalAdmin,
            companyAdmin1,
            companyAdmin2,
            studentUser1,
            studentUser2,
            studentProfile1,
            studentProfile2,
            internship1,
            internship2,
            material1,
            material2,
            feedbackForm,
            application1,
            application2,
            feedbackResponse);

        await dbContext.SaveChangesAsync();
    }
}