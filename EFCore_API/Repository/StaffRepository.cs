using EFCore_API.Context;
using EFCore_API.Model;
using EFCore_API.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace EFCore_API.Repository
{
    public class StaffRepository : IStaffRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public StaffRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Staff>> Get()
        {
            return await _dbContext.Staff.Include(x => x.Details).ToListAsync();
        }

        public async Task<Staff> GetById(int id)
        {
            return await _dbContext.Staff.Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task Add(Staff staff)
        {
            await _dbContext.AddAsync(staff);
            await _dbContext.SaveChangesAsync();
        }

        public async Task AddBulk(List<Staff> staffs)
        {
            await _dbContext.AddRangeAsync(staffs);
            await _dbContext.SaveChangesAsync();
        }

        public async Task Update(Staff existing, Staff updated)
        {
            _dbContext.Staff.Entry(existing).CurrentValues.SetValues(updated);
            _dbContext.Entry(existing.Details).CurrentValues.SetValues(updated.Details);

            await _dbContext.SaveChangesAsync();
        }

        public async Task Delete(Staff staff)
        {
            _dbContext.Staff.Remove(staff);
            await _dbContext.SaveChangesAsync();
        }
    }
}   
