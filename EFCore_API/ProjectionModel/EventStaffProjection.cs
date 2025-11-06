namespace EFCore_API.ProjectionModel
{
    public class EventStaffProjection
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public List<string> Staffs { get; set; }
    }
}
