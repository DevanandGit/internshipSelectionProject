using InternshipPortal.Api.Contracts;
using InternshipPortal.Api.Data;
using InternshipPortal.Api.Domain.Entities;
using InternshipPortal.Api.Domain.Enums;
using InternshipPortal.Api.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternshipPortal.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ApiControllerBase
{
    [HttpPost("register-student")]
    public async Task<ActionResult<AuthResponse>> RegisterStudent(RegisterStudentRequest request)
    {
        var emailExists = await DbContext.Users.AnyAsync(user => user.Email == request.Email);
        if (emailExists)
        {
            return Conflict("Email already exists.");
        }

        var collegeExists = await DbContext.Colleges.AnyAsync(college => college.Id == request.CollegeId);
        if (!collegeExists)
        {
            return BadRequest("Invalid college.");
        }

        var user = new ApplicationUser
        {
            FullName = request.FullName,
            Email = request.Email,
            PasswordHash = PortalCrypto.HashPassword(request.Password),
            Role = UserRole.Student,
            IsEmailVerified = false
        };

        var profile = new StudentProfile
        {
            User = user,
            CollegeId = request.CollegeId,
            RegistrationNumber = request.RegistrationNumber,
            Department = request.Department,
            CourseName = request.CourseName,
            PassingYear = request.PassingYear,
            Cgpa = request.Cgpa,
            BacklogCount = request.BacklogCount,
            ResumeUrl = request.ResumeUrl,
            IsProfileComplete = true
        };

        DbContext.Users.Add(user);
        DbContext.StudentProfiles.Add(profile);
        await DbContext.SaveChangesAsync();

        return Ok(new AuthResponse(user.Id, user.FullName, user.Email, user.Role, user.Id.ToString("N")));
    }

    [HttpPost("register-company")]
    public async Task<ActionResult<AuthResponse>> RegisterCompany(RegisterCompanyRequest request)
    {
        var company = new Company
        {
            Name = request.CompanyName,
            Website = request.Website,
            ContactEmail = request.ContactEmail,
            ContactPersonName = request.ContactPersonName
        };

        var user = new ApplicationUser
        {
            FullName = request.FullName,
            Email = request.Email,
            PasswordHash = PortalCrypto.HashPassword(request.Password),
            Role = UserRole.CompanyAdmin,
            Company = company,
            IsEmailVerified = false
        };

        DbContext.Companies.Add(company);
        DbContext.Users.Add(user);
        await DbContext.SaveChangesAsync();

        return Ok(new AuthResponse(user.Id, user.FullName, user.Email, user.Role, user.Id.ToString("N")));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var user = await DbContext.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (user is null || !PortalCrypto.VerifyPassword(request.Password, user.PasswordHash))
        {
            return Unauthorized("Invalid email or password.");
        }

        user.LastLoginAt = DateTime.UtcNow;
        await DbContext.SaveChangesAsync();

        return Ok(new AuthResponse(user.Id, user.FullName, user.Email, user.Role, user.Id.ToString("N")));
    }

    [HttpPost("send-otp")]
    public async Task<ActionResult<OtpResponse>> SendOtp(SendOtpRequest request)
    {
        var user = await DbContext.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (user is null)
        {
            return NotFound("User not found.");
        }

        var code = PortalCrypto.GenerateOtpCode();
        var otp = new EmailVerificationOtp
        {
            UserId = user.Id,
            CodeHash = PortalCrypto.HashValue(code),
            Purpose = request.Purpose,
            ExpiresAt = DateTime.UtcNow.AddMinutes(10),
            SentToEmail = user.Email
        };

        DbContext.EmailVerificationOtps.Add(otp);
        await DbContext.SaveChangesAsync();

        return Ok(new OtpResponse($"OTP generated for {user.Email}. In a real app this would be emailed.", code));
    }

    [HttpPost("verify-otp")]
    public async Task<ActionResult<OtpResponse>> VerifyOtp(VerifyOtpRequest request)
    {
        var user = await DbContext.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (user is null)
        {
            return NotFound("User not found.");
        }

        var otp = await DbContext.EmailVerificationOtps
            .Where(item => item.UserId == user.Id && item.Purpose == request.Purpose && item.VerifiedAt == null)
            .OrderByDescending(item => item.CreatedAt)
            .FirstOrDefaultAsync();

        if (otp is null || otp.ExpiresAt < DateTime.UtcNow)
        {
            return BadRequest("OTP expired or not found.");
        }

        otp.AttemptCount++;
        if (!PortalCrypto.VerifyValue(request.Code, otp.CodeHash))
        {
            await DbContext.SaveChangesAsync();
            return BadRequest("Invalid OTP.");
        }

        otp.VerifiedAt = DateTime.UtcNow;
        user.IsEmailVerified = true;
        await DbContext.SaveChangesAsync();

        return Ok(new OtpResponse("OTP verified successfully."));
    }

    [HttpPost("resend-otp")]
    public Task<ActionResult<OtpResponse>> ResendOtp(SendOtpRequest request) => SendOtp(request);

    [HttpPost("forgot-password")]
    public async Task<ActionResult<OtpResponse>> ForgotPassword(ForgotPasswordRequest request)
    {
        var user = await DbContext.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (user is null)
        {
            return NotFound("User not found.");
        }

        var code = PortalCrypto.GenerateOtpCode();
        DbContext.EmailVerificationOtps.Add(new EmailVerificationOtp
        {
            UserId = user.Id,
            CodeHash = PortalCrypto.HashValue(code),
            Purpose = OtpPurpose.PasswordReset,
            ExpiresAt = DateTime.UtcNow.AddMinutes(10),
            SentToEmail = user.Email
        });

        await DbContext.SaveChangesAsync();
        return Ok(new OtpResponse("Password reset OTP generated.", code));
    }

    [HttpPost("reset-password")]
    public async Task<ActionResult<OtpResponse>> ResetPassword(ResetPasswordRequest request)
    {
        var user = await DbContext.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (user is null)
        {
            return NotFound("User not found.");
        }

        var otp = await DbContext.EmailVerificationOtps
            .Where(item => item.UserId == user.Id && item.Purpose == OtpPurpose.PasswordReset && item.VerifiedAt == null)
            .OrderByDescending(item => item.CreatedAt)
            .FirstOrDefaultAsync();

        if (otp is null || otp.ExpiresAt < DateTime.UtcNow || !PortalCrypto.VerifyValue(request.Code, otp.CodeHash))
        {
            return BadRequest("Invalid or expired reset code.");
        }

        user.PasswordHash = PortalCrypto.HashPassword(request.NewPassword);
        otp.VerifiedAt = DateTime.UtcNow;
        await DbContext.SaveChangesAsync();

        return Ok(new OtpResponse("Password reset successfully."));
    }
}
