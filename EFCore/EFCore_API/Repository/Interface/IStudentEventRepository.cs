using EFCore_API.Model;
using EFCore_API.ProjectionModel;

namespace EFCore_API.Repository.Interface
{
    public interface IStudentEventRepository
    {
        Task<IEnumerable<StudentEvent>> Get();

        Task<IEnumerable<StudentEventProjection>> GetProjection();

        Task<StudentEvent> GetByIds(int studentId, int eventId);

        Task Add(StudentEvent studentEvent);

        Task Update(StudentEvent existing, StudentEvent updated);

        Task Delete(StudentEvent studentEvent);
    }
}
