using EFCORE_INTERCEPTOR.Data;
using EFCORE_INTERCEPTOR.Interceptors;
using Microsoft.EntityFrameworkCore;

// 1. Create interceptor
var interceptor = new MyCommandInterceptor();

// 2. Configure SQL Server DbContext options
var options = new DbContextOptionsBuilder<AppDbContext>()
    .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=InterceptorDemo;Trusted_Connection=True;TrustServerCertificate=True;")
    .AddInterceptors(interceptor)
    .Options;

// 3. Ensure database exists
using (var db = new AppDbContext(options, interceptor))
{
    db.Database.EnsureDeleted();
    db.Database.EnsureCreated();
}

// 4. Test SQL logging
using (var db = new AppDbContext(options, interceptor))
{
    db.People.Add(new Person { Name = "John" });
    db.SaveChanges();     // <-- Interceptor logs SQL
}

Console.WriteLine("Done. Press any key...");
Console.ReadKey();
