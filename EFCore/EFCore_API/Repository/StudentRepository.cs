using EFCore_API.Context;
using EFCore_API.Model;
using EFCore_API.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace EFCore_API.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public StudentRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Student>> Get()
        {
            return await _dbContext.Student.ToListAsync();
        }

        public async Task<Student> GetById(int id)
        {
            return await _dbContext.Student.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task Add(Student student)
        {
            await _dbContext.AddAsync(student);
            await _dbContext.SaveChangesAsync();
        }

        public async Task Update(Student existing, Student updated)
        {
            _dbContext.Student.Entry(existing).CurrentValues.SetValues(updated);

            await _dbContext.SaveChangesAsync();
        }

        public async Task Delete(Student student)
        {
            _dbContext.Student.Remove(student);
            await _dbContext.SaveChangesAsync();
        }
    }
}
