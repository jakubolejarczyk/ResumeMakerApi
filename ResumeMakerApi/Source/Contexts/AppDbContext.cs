using Microsoft.EntityFrameworkCore;
using ResumeMakerApi.Source.Entities;

namespace ResumeMakerApi.Source.Contexts;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<CompanyEntity> Companies => Set<CompanyEntity>();

    public DbSet<EducationEntity> Educations => Set<EducationEntity>();

    public DbSet<ExperienceDescriptionEntity> ExperienceDescriptions => Set<ExperienceDescriptionEntity>();

    public DbSet<ExperienceEntity> Experiences => Set<ExperienceEntity>();

    public DbSet<LinkEntity> Links => Set<LinkEntity>();

    public DbSet<ResumeEntity> Resumes => Set<ResumeEntity>();

    public DbSet<SkillCategoryEntity> SkillCategories => Set<SkillCategoryEntity>();

    public DbSet<SkillEntity> Skills => Set<SkillEntity>();

    public DbSet<UserEntity> Users => Set<UserEntity>();
}
