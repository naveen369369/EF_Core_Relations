using Crud_Using_EF_Core.Data.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Crud_Using_EF_Core.Configuration
{
    public class StudentConfiguration : IEntityTypeConfiguration<StudentDetails>
    {
        public void Configure(EntityTypeBuilder<StudentDetails> entity)
        {
            entity.ToTable("StudentDetails");
            entity.Property(x => x.FirstName)
               .IsRequired()
               .HasMaxLength(100);
            entity.Property(x => x.LastName)
            .IsRequired()
            .HasMaxLength(100);
            entity.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(50);
            entity.HasKey(x => x.Id);
            entity.Property(x => x.CompleteName)
                .HasComputedColumnSql("[FirstName] +' '+[LastName]");
        }
    }
}
