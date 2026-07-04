using Crud_Using_EF_Core.Configuration;
using Crud_Using_EF_Core.Data.Model;
using Crud_Using_EF_Core.Data.Relationships;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Crud_Using_EF_Core.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions options) : base(options)
        {

        }

      public DbSet<StudentDetails> StudentDetails {  get; set; }
      public DbSet<Employee> Empolyee { get; set; }
      public DbSet<Passport> Passport { get; set; }
      public DbSet<Passport> Department { get; set; }
      public DbSet<Courses> Courses { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new StudentConfiguration());

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDBContext).Assembly);
            base.OnModelCreating(modelBuilder);

        }
    }
}
