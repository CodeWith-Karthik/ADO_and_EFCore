using EFCore_API.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFCore_API.ModelConfiguration
{
    public class StaffDetailsConfiguration : IEntityTypeConfiguration<StaffDetails>
    {
        public void Configure(EntityTypeBuilder<StaffDetails> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.PersonalEmailAddress).IsRequired();

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint(
                    "CK_StaffDetails_PersonalEmailAddress",
                    "[PersonalEmailAddress] LIKE '_%@_%._%'"
                );
            });

            builder.Property(x => x.PhoneNumber).HasMaxLength(10).IsRequired();

            builder.Property(x => x.DateOfBirth).IsRequired();

            builder.Property(x => x.Address).IsRequired();

            builder.HasOne(x => x.Staff)
                   .WithOne(x => x.Details)
                   .HasForeignKey<StaffDetails>(x => x.StaffId)
                   .OnDelete(DeleteBehavior.Restrict)
                   .IsRequired();
        }
    }
}
