using EFCore_API.Model;

namespace EFCore_API.Repository.Interface
{
    public interface IStaffRepository
    {
        Task<IEnumerable<Staff>> Get();

        Task<Staff> GetById(int id);

        Task Add(Staff staff);

        Task AddBulk(List<Staff> staffs);

        Task Update(Staff existing, Staff updated);

        Task Delete(Staff staff);
    }
}
