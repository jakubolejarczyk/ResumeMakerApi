using Microsoft.EntityFrameworkCore;
using ResumeMakerApi.Source.Databases.Models;

namespace ResumeMakerApi.Source.Databases.Contexts;

public class DatabaseContext(DbContextOptions<DatabaseContext> options) : DbContext(options)
{
    public DbSet<UsersDatabaseModel> Users => Set<UsersDatabaseModel>();

    public DbSet<LinksDatabaseModel> Links => Set<LinksDatabaseModel>();

    public DbSet<ResumesDatabaseModel> Resumes => Set<ResumesDatabaseModel>();
}
