using InternshipPortal.Api.Domain.Entities;
using InternshipPortal.Api.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace InternshipPortal.Api.Data;

public sealed class InternshipPortalDbContext : DbContext
{
    public InternshipPortalDbContext(DbContextOptions<InternshipPortalDbContext> options)
        : base(options)
    {
    }

    public DbSet<ApplicationUser> Users => Set<ApplicationUser>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<College> Colleges => Set<College>();
    public DbSet<StudentProfile> StudentProfiles => Set<StudentProfile>();
    public DbSet<Internship> Internships => Set<Internship>();
    public DbSet<InternshipEligibilityCriteria> InternshipEligibilityCriteria => Set<InternshipEligibilityCriteria>();
    public DbSet<InternshipApplication> InternshipApplications => Set<InternshipApplication>();
    public DbSet<InternshipMaterial> InternshipMaterials => Set<InternshipMaterial>();
    public DbSet<FeedbackForm> FeedbackForms => Set<FeedbackForm>();
    public DbSet<FeedbackResponse> FeedbackResponses => Set<FeedbackResponse>();
    public DbSet<EmailVerificationOtp> EmailVerificationOtps => Set<EmailVerificationOtp>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.ToTable("Users");
            entity.HasIndex(user => user.Email).IsUnique();
            entity.Property(user => user.Role).HasConversion<string>();
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasIndex(company => company.Name).IsUnique();
        });

        modelBuilder.Entity<StudentProfile>(entity =>
        {
            entity.HasIndex(profile => profile.UserId).IsUnique();
            entity.HasOne(profile => profile.User)
                .WithOne(user => user.StudentProfile)
                .HasForeignKey<StudentProfile>(profile => profile.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(profile => profile.College)
                .WithMany(college => college.StudentProfiles)
                .HasForeignKey(profile => profile.CollegeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.HasOne(user => user.Company)
                .WithMany(company => company.Users)
                .HasForeignKey(user => user.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Internship>(entity =>
        {
            entity.HasOne(internship => internship.Company)
                .WithMany(company => company.Internships)
                .HasForeignKey(internship => internship.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<InternshipEligibilityCriteria>(entity =>
        {
            entity.Property(criteria => criteria.RequiredRole).HasConversion<string>();
            entity.HasIndex(criteria => criteria.InternshipId).IsUnique();
            entity.HasOne(criteria => criteria.Internship)
                .WithOne(internship => internship.Criteria)
                .HasForeignKey<InternshipEligibilityCriteria>(criteria => criteria.InternshipId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<InternshipApplication>(entity =>
        {
            entity.Property(application => application.Status).HasConversion<string>();
            entity.HasIndex(application => new { application.InternshipId, application.StudentProfileId }).IsUnique();

            entity.HasOne(application => application.Internship)
                .WithMany(internship => internship.Applications)
                .HasForeignKey(application => application.InternshipId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(application => application.StudentProfile)
                .WithMany(profile => profile.Applications)
                .HasForeignKey(application => application.StudentProfileId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(application => application.ReviewedBy)
                .WithMany(user => user.ReviewedApplications)
                .HasForeignKey(application => application.ReviewedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<InternshipMaterial>(entity =>
        {
            entity.Property(material => material.MaterialType).HasConversion<string>();
            entity.HasOne(material => material.Internship)
                .WithMany(internship => internship.Materials)
                .HasForeignKey(material => material.InternshipId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(material => material.UploadedBy)
                .WithMany(user => user.UploadedMaterials)
                .HasForeignKey(material => material.UploadedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<FeedbackForm>(entity =>
        {
            entity.HasOne(form => form.Internship)
                .WithMany(internship => internship.FeedbackForms)
                .HasForeignKey(form => form.InternshipId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<FeedbackResponse>(entity =>
        {
            entity.HasIndex(response => new { response.FeedbackFormId, response.StudentProfileId }).IsUnique();
            entity.HasOne(response => response.FeedbackForm)
                .WithMany(form => form.Responses)
                .HasForeignKey(response => response.FeedbackFormId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(response => response.StudentProfile)
                .WithMany(profile => profile.FeedbackResponses)
                .HasForeignKey(response => response.StudentProfileId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<EmailVerificationOtp>(entity =>
        {
            entity.Property(otp => otp.Purpose).HasConversion<string>();
            entity.HasOne(otp => otp.User)
                .WithMany(user => user.EmailVerificationOtps)
                .HasForeignKey(otp => otp.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}