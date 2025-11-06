using EFCore_API.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFCore_API.ModelConfiguration
{
    public class StaffConfiguration : IEntityTypeConfiguration<Staff>
    {
        public void Configure(EntityTypeBuilder<Staff> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name).HasMaxLength(100).IsRequired();

            builder.Property(x => x.OfficialEmailAddress).IsRequired();

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint(
                    "CK_Staff_OfficialEmailAddress",
                    "[OfficialEmailAddress] LIKE '_%@_%._%'"
                );
            });
        }
    }
}
