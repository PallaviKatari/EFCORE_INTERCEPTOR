using EFCORE_INTERCEPTOR.Interceptors;
using Microsoft.EntityFrameworkCore;

namespace EFCORE_INTERCEPTOR.Data
{
    public class AppDbContext : DbContext
    {
        private readonly MyCommandInterceptor _interceptor;

        public AppDbContext(DbContextOptions<AppDbContext> options,
                            MyCommandInterceptor interceptor)
            : base(options)
        {
            _interceptor = interceptor;
        }

        public DbSet<Person> People => Set<Person>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.AddInterceptors(_interceptor);
        }
    }

    public class Person
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }

}
