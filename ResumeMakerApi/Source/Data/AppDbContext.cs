using Microsoft.EntityFrameworkCore;

namespace ResumeMakerApi.Source.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<UsersData> Users => Set<UsersData>();
}
