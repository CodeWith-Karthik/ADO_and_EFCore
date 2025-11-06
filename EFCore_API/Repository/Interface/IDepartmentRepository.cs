using EFCore_API.Model;

namespace EFCore_API.Repository.Interface
{
    public interface IDepartmentRepository
    {
        Task<IEnumerable<Department>> Get();

        Task<Department> GetById(int id);

        Task Add(Department department);

        Task Update(Department existing, Department updated);

        Task Delete(Department department);
    }
}
