using EFCore_API.Context;
using EFCore_API.Model;
using EFCore_API.ProjectionModel;
using EFCore_API.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace EFCore_API.Repository
{
    public class StaffEventRepository : IStaffEventRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public StaffEventRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<StaffEvent>> Get()
        {
            return await _dbContext.StaffEvent.Include(x => x.Staff).Include(x => x.Event).ToListAsync();
        }

        public async Task<IEnumerable<StaffEventProjection>> GetProjection()
        {
            var result = await _dbContext.StaffEvent
                                 .Select(se => new StaffEventProjection
                                 {
                                     StaffId = se.StaffId,
                                     Staff = se.Staff.Name,
                                     EventId = se.EventId,
                                     Event = se.Event.Name,
                                 }).ToListAsync();

            return result;
        }

        public async Task<StaffEvent> GetByIds(int staffId, int eventId)
        {
            return await _dbContext.StaffEvent.Include(x => x.Staff).Include(x => x.Event).FirstOrDefaultAsync(x => x.StaffId == staffId && x.EventId == eventId);
        }

        public async Task Add(StaffEvent staffEvent)
        {
            await _dbContext.AddAsync(staffEvent);
            await _dbContext.SaveChangesAsync();
        }

        public async Task Update(StaffEvent existing, StaffEvent updated)
        {
            _dbContext.StaffEvent.Entry(existing).CurrentValues.SetValues(updated);

            await _dbContext.SaveChangesAsync();
        }

        public async Task Delete(StaffEvent staffEvent)
        {
            _dbContext.StaffEvent.Remove(staffEvent);
            await _dbContext.SaveChangesAsync();
        }
    }
}
