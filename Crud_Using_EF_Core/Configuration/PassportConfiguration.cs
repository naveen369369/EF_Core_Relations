using Crud_Using_EF_Core.Data.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Crud_Using_EF_Core.Configuration
{
    public class PassportConfiguration : IEntityTypeConfiguration<Passport>
    {
            public void Configure(EntityTypeBuilder<Passport> builder)
            {
                builder.ToTable("Passport");
        }
        }
    }

