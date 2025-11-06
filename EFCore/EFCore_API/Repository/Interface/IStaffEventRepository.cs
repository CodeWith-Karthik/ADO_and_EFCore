using EFCore_API.Model;
using EFCore_API.ProjectionModel;

namespace EFCore_API.Repository.Interface
{
    public interface IStaffEventRepository
    {
        Task<IEnumerable<StaffEvent>> Get();

        Task<IEnumerable<StaffEventProjection>> GetProjection();

        Task<StaffEvent> GetByIds(int staffId, int eventId);

        Task Add(StaffEvent staffEvent);

        Task Update(StaffEvent existing, StaffEvent updated);

        Task Delete(StaffEvent staffEvent);
    }
}
