using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace StudyTasks.Infrastructure.Persistence;

public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<StudyTasksDbContext>
{
    public StudyTasksDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<StudyTasksDbContext>();

        optionsBuilder.UseSqlServer(
            "Server=(localdb)\\MSSQLLocalDB;Database=StudyTasksDb;Trusted_Connection=True;TrustServerCertificate=True;");

        return new StudyTasksDbContext(optionsBuilder.Options);
    }
}