# Internship Portal Database Design

This project is scaffolded for an ASP.NET Core Web API with EF Core and a SQLite development database.

## Core business rules

- A student can create one profile linked to one user account.
- A student can belong to one college.
- Each internship belongs to one company.
- Each internship can have one eligibility criteria record.
- Internship applications are unique per student and internship.
- Internship materials are attached to an internship and uploaded by an admin or company user.
- Feedback forms can be opened or closed by an admin.
- OTP records are stored hashed and expire after a short period.

## Tables

- `Users`
  - Stores student, company admin, and portal admin accounts.
  - Includes email verification state and optional company ownership.

- `Companies`
  - Company master data.

- `Colleges`
  - College master data for student profiles.

- `StudentProfiles`
  - One-to-one student profile with academic details such as CGPA and backlog count.

- `Internships`
  - Internship posting data with application window and max openings.

- `InternshipEligibilityCriteria`
  - Eligibility rules such as minimum CGPA, maximum backlogs, allowed departments, and email verification requirement.

- `InternshipApplications`
  - Student applications, review status, reviewer, and rejection remarks.

- `InternshipMaterials`
  - Study materials or documents uploaded for students.

- `FeedbackForms`
  - Feedback form state for an internship.

- `FeedbackResponses`
  - Student feedback submissions.

- `EmailVerificationOtps`
  - OTP and verification token tracking.

## Important indexes

- `Users.Email` unique.
- `Companies.Name` unique.
- `StudentProfiles.UserId` unique.
- `InternshipEligibilityCriteria.InternshipId` unique.
- `InternshipApplications(InternshipId, StudentProfileId)` unique.
- `FeedbackResponses(FeedbackFormId, StudentProfileId)` unique.

## Suggested workflow

1. Student registers and receives OTP verification.
2. Student completes profile and academic details.
3. Internship listing is filtered by eligibility rules and application deadline.
4. Student applies to eligible internships.
5. Company or admin reviews applications and updates status.
6. System sends acceptance or rejection emails.
7. Admin uploads study materials and controls feedback availability.