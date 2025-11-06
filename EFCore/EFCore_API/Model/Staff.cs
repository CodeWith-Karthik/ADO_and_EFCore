namespace EFCore_API.Model
{
    public class Staff
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string OfficialEmailAddress { get; set; }

        public StaffDetails Details { get; set; }

        public ICollection<StaffEvent> StaffEvents { get; set; }
    }
}
