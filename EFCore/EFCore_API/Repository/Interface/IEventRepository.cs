using EFCore_API.Model;
using EFCore_API.ProjectionModel;

namespace EFCore_API.Repository.Interface
{
    public interface IEventRepository
    {
        Task<IEnumerable<Event>> Get();

        Task<IEnumerable<EventStaffProjection>> GetStaff();

        Task<IEnumerable<EventStudentProjection>> GetStudent();

        Task<Event> GetById(int id);

        Task Add(Event eventObj);


        Task Update(Event existing, Event updated);

        Task Delete(Event eventeventObj);
    }
}
