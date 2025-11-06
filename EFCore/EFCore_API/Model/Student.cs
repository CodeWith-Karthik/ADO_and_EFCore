using EFCore_API.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCore_API.Model
{
    public class Student
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required]
        public Gender Gender { get; set; }

        [Range(18, 30)]
        public int Age { get; set; }

        public string Address { get; set; }

        [MaxLength(10)]
        public string PhoneNumber { get; set; }

        [Required]
        public int DepartmentId { get; set; }

        [ForeignKey(nameof(DepartmentId))]
        public Department Department { get; set; }

        public ICollection<StudentEvent> StudentEvents { get; set; }
    }
}
