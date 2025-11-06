using EFCore_API.Context;
using EFCore_API.Model;
using EFCore_API.ProjectionModel;
using EFCore_API.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace EFCore_API.Repository
{
    public class StudentEventRepository : IStudentEventRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public StudentEventRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<StudentEvent>> Get()
        {
            return await _dbContext.StudentEvent.Include(x => x.Student).Include(x => x.Event).ToListAsync();
        }

        public async Task<IEnumerable<StudentEventProjection>> GetProjection()
        {
            var result = await _dbContext.StudentEvent
                                 .Select(se => new StudentEventProjection
                                 {
                                     StudentId = se.StudentId,
                                     Student = se.Student.Name,
                                     EventId = se.EventId,
                                     Event = se.Event.Name,
                                 }).ToListAsync();

            return result;
        }

        public async Task<StudentEvent> GetByIds(int studentId, int eventId)
        {
            return await _dbContext.StudentEvent.Include(x => x.Student).Include(x => x.Event).FirstOrDefaultAsync(x => x.StudentId == studentId && x.EventId == eventId);
        }

        public async Task Add(StudentEvent studentEvent)
        {
            await _dbContext.AddAsync(studentEvent);
            await _dbContext.SaveChangesAsync();
        }

        public async Task Update(StudentEvent existing, StudentEvent updated)
        {
            _dbContext.StudentEvent.Entry(existing).CurrentValues.SetValues(updated);

            await _dbContext.SaveChangesAsync();
        }

        public async Task Delete(StudentEvent studentEvent)
        {
            _dbContext.StudentEvent.Remove(studentEvent);
            await _dbContext.SaveChangesAsync();
        }
    }
}
