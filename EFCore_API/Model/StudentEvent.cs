using System.ComponentModel.DataAnnotations.Schema;

namespace EFCore_API.Model
{
    public class StudentEvent
    {
        public int StudentId { get; set; }

        [ForeignKey(nameof(StudentId))]
        public Student Student { get; set; }

        public int EventId { get; set; }

        [ForeignKey(nameof(EventId))]
        public Event Event { get; set; }
    }
}
