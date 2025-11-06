using EFCore_API.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFCore_API.ModelConfiguration
{
    public class StudentEventConfiguration : IEntityTypeConfiguration<StudentEvent>
    {
        public void Configure(EntityTypeBuilder<StudentEvent> builder)
        {
            builder.HasKey(x => new { x.EventId, x.StudentId });

            // Many-to-many via join entity
            builder.HasOne(x => x.Student)
                   .WithMany(s => s.StudentEvents)
                   .HasForeignKey(x => x.StudentId);

            builder.HasOne(x => x.Event)
                   .WithMany(e => e.StudentEvents)
                   .HasForeignKey(x => x.EventId);
        }
    }
}
