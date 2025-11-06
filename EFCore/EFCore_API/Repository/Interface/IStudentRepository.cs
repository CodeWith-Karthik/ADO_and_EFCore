using EFCore_API.Model;

namespace EFCore_API.Repository.Interface
{
    public interface IStudentRepository
    {
        Task<IEnumerable<Student>> Get();

        Task<Student> GetById(int id);

        Task Add(Student student);

        Task Update(Student existing, Student updated);

        Task Delete(Student student);
    }
}
