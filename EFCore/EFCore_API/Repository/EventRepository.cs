using EFCore_API.Common;
using EFCore_API.Context;
using EFCore_API.Model;
using EFCore_API.ProjectionModel;
using EFCore_API.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace EFCore_API.Repository
{
    public class EventRepository : IEventRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public EventRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Event>> Get()
        {
            return await _dbContext.Event.Include(x => x.StudentEvents).ToListAsync();
        }

        public async Task<IEnumerable<EventStaffProjection>> GetStaff()
        {
            var result = await _dbContext.Event
                               .Where(e => e.EventType == EventType.Staff)
                               .Select(e => new EventStaffProjection
                               {
                                   Id = e.Id,
                                   Name = e.Name,
                                   Staffs = e.StaffEvents.Select(x => x.Staff.Name).ToList(),
                               }).ToListAsync();
            return result;
        }

        public async Task<IEnumerable<EventStudentProjection>> GetStudent()
        {
            var result = await _dbContext.Event
                               .Where(e => e.EventType == EventType.Student)
                               .Select(e => new EventStudentProjection
                               {
                                   Id = e.Id,
                                   Name = e.Name,
                                   Students = e.StudentEvents.Select(x => x.Student.Name).ToList(),
                               }).ToListAsync();
            return result;
        }

        public async Task<Event> GetById(int id)
        {
            return await _dbContext.Event.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task Add(Event eventObj)
        {
            await _dbContext.Event.AddAsync(eventObj);
            await _dbContext.SaveChangesAsync();
        }

        public async Task Update(Event existing, Event updated)
        {
            _dbContext.Event.Entry(existing).CurrentValues.SetValues(updated);

            await _dbContext.SaveChangesAsync();
        }

        public async Task Delete(Event eventObj)
        {
            _dbContext.Event.Remove(eventObj);
            await _dbContext.SaveChangesAsync();
        }
    }
}
