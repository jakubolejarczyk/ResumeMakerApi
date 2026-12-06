using Microsoft.EntityFrameworkCore;
using ResumeMakerApi.Source.Entities;

namespace ResumeMakerApi.Source.Databases.Contexts;

public class DatabaseContext(DbContextOptions<DatabaseContext> options) : DbContext(options)
{
    public DbSet<UsersEntity> Users => Set<UsersEntity>();

    public DbSet<LinksEntity> Links => Set<LinksEntity>();

    public DbSet<ResumesDatabaseModel> Resumes => Set<ResumesDatabaseModel>();
}
