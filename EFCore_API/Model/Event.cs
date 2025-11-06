using EFCore_API.Common;

namespace EFCore_API.Model
{
    public class Event
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public EventType EventType { get; set; }

        public ICollection<StudentEvent> StudentEvents { get; set; }

        public ICollection<StaffEvent> StaffEvents { get; set; }
    }
}
