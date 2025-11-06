using EFCore_API.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFCore_API.ModelConfiguration
{
    public class StaffEventConfiguration : IEntityTypeConfiguration<StaffEvent>
    {
        public void Configure(EntityTypeBuilder<StaffEvent> builder)
        {
            builder.HasKey(x => new { x.EventId, x.StaffId });

            // Many-to-many via join entity
            builder.HasOne(x => x.Staff)
                   .WithMany(s => s.StaffEvents)
                   .HasForeignKey(x => x.StaffId);

            builder.HasOne(x => x.Event)
                   .WithMany(e => e.StaffEvents)
                   .HasForeignKey(x => x.EventId);
        }
    }
}
