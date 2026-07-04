using Crud_Using_EF_Core.Data.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Crud_Using_EF_Core.Configuration
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.ToTable("Employee");
            builder.HasOne(x => x.Passport)
                   .WithOne(x => x.Employee)
                   .HasForeignKey<Passport>(a => a.EmployeeId)
                   .OnDelete(DeleteBehavior.Cascade);
                   
           
        }
    }
}
