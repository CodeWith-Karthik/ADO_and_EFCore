using EFCore_API.Context;
using EFCore_API.Model;
using EFCore_API.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace EFCore_API.Repository
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public DepartmentRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Department>> Get()
        {
            //return await _dbContext.Department.ToListAsync();

            var departments = _dbContext.Department.FromSqlRaw("SELECT * FROM dbo.department").ToList();

            return departments;
        }

        public async Task<Department> GetById(int id)
        {
            //return await _dbContext.Department.FirstOrDefaultAsync(x => x.Id == id);

            var department = _dbContext.Department.FromSqlRaw("SELECT * FROM dbo.department WHERE Id={0}", id).FirstOrDefault();

            return department;
        }

        public async Task Add(Department department)
        {
            await _dbContext.AddAsync(department);
            await _dbContext.SaveChangesAsync();
        }

        public async Task Update(Department existing, Department updated)
        {
            _dbContext.Department.Entry(existing).CurrentValues.SetValues(updated);

            await _dbContext.SaveChangesAsync();
        }

        public async Task Delete(Department department)
        {
            _dbContext.Department.Remove(department);
            await _dbContext.SaveChangesAsync();
        }
    }
}
