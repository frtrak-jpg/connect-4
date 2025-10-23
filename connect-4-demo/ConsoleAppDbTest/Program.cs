// See https://aka.ms/new-console-template for more information

using ConsoleAppDbTest.Dal;
using Microsoft.EntityFrameworkCore;
 
Console.WriteLine("Hello, World!");

// replace <@UNI_ID_HERE@> with your UNI-ID.
var connectionString = "yout_db_here";

    var contextOptions = new DbContextOptionsBuilder<AppDbContext>()
        .UseSqlite(connectionString) // this is a specific microsoft sql server
        .EnableDetailedErrors()
        .EnableSensitiveDataLogging()
        .Options;
    //sqlite is a good library based sql kind of server 

// "using" automatically gets everything disposed correctly when variable goes out of scope
using var context = new AppDbContext(contextOptions);
    // use your db context

 
 