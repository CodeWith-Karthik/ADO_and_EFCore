using System.ComponentModel.DataAnnotations.Schema;

namespace EFCore_API.Model
{
    public class StaffEvent
    {
        public int StaffId { get; set; }

        [ForeignKey(nameof(StaffId))]
        public Staff Staff { get; set; }

        public int EventId { get; set; }

        [ForeignKey(nameof(EventId))]
        public Event Event { get; set; }
    }
}
