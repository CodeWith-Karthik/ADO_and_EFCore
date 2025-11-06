using EFCore_API.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFCore_API.ModelConfiguration
{
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name).HasMaxLength(100).IsRequired();

            builder.Property(x => x.Gender).IsRequired();

            builder.Property(x => x.Age).IsRequired();

            builder.ToTable(tb =>
            {
                //tb.HasCheckConstraint("CK_Student_Age", "[Age] >= 18");
                tb.HasCheckConstraint("CK_Student_Age", "[Age] >= 18 AND [Age] < 30");
            });

            builder.Property(x => x.PhoneNumber).HasMaxLength(10);

            builder.HasOne(x => x.Department) // Student has ONE Department
                   .WithMany(x => x.Students) // Department has MANY Students
                   .HasForeignKey(x => x.DepartmentId) // FK in Student
                   .IsRequired();  // FK cannot be null (every student must belong to a department)
        }
    }
}
