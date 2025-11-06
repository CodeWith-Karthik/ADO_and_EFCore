using ADO_NET_API.Model;

namespace ADO_NET_API.Repository
{
    public interface IDepartmentRepository
    {
        Task<IEnumerable<Department>> Get();

        Task<Department> GetById(int id);

        Task Add(Department department);

        Task Update(Department department);

        Task Delete(int id);
    }
}
