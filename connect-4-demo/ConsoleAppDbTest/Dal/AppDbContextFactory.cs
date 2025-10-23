using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ConsoleAppDbTest.Dal;

//appdbcontextfactory is a spacially interfaced built class that knows how to initialise my database
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlite("Data source=app.db");
        return new AppDbContext(optionsBuilder.Options);
    }
}