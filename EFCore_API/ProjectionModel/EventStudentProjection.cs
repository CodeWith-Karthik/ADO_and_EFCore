namespace EFCore_API.ProjectionModel
{
    public class EventStudentProjection
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public List<string> Students { get; set; }
    }
}
