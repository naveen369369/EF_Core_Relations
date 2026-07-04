using Crud_Using_EF_Core.Data.Model;
using Crud_Using_EF_Core.Data.Relationships;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Crud_Using_EF_Core.Configuration
{
    public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable("Department");
            builder.HasMany(e => e.Employees)
                       .WithOne(e => e.Department)
                       .HasForeignKey(e => e.DepartmentId)
                       .OnDelete(DeleteBehavior.Cascade);
            }
        }
    }
