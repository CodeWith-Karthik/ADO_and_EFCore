namespace EFCore_API.Model
{
    public class StaffDetails
    {
        public int Id { get; set; }

        public int StaffId { get; set; }

        public Staff Staff { get; set; }

        public string PersonalEmailAddress { get; set; }

        public string PhoneNumber { get; set; }

        public DateOnly DateOfBirth { get; set; }

        public string Address { get; set; }
    }
}
