using Crud_Using_EF_Core.Data.Relationships;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Crud_Using_EF_Core.Configuration
{
    public class CoursesConfiguration : IEntityTypeConfiguration<Courses>
    {
        public void Configure(EntityTypeBuilder<Courses> builder)
        {
            builder.ToTable("Courses");
            builder.HasMany(s => s.Employees)
                   .WithMany(c => c.Courses);
        }
    }

}
