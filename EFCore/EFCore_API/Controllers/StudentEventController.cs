using EFCore_API.Model;
using EFCore_API.Repository.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EFCore_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentEventController : ControllerBase
    {

        private readonly IStudentEventRepository _studentEventRepository;

        public StudentEventController(IStudentEventRepository studentEventRepository)
        {
            _studentEventRepository = studentEventRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _studentEventRepository.Get();

            if (result == null) return NotFound();

            return Ok(result);
        }

        [HttpGet("Projection")]
        public async Task<IActionResult> GetProjection()
        {
            var result = await _studentEventRepository.GetProjection();

            if (result == null) return NotFound();

            return Ok(result);
        }


        [HttpGet("{studentId}/{eventId}")]
        public async Task<IActionResult> Get(int studentId, int eventId)
        {
            var result = await _studentEventRepository.GetByIds(studentId, eventId);

            if (result == null) return NotFound();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(StudentEvent studentEvent)
        {
            await _studentEventRepository.Add(studentEvent);

            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update(int studentId, int eventId, StudentEvent studentEvent)
        {
            var existing = await _studentEventRepository.GetByIds(studentId, eventId);
            if (existing == null) return NotFound();

            await _studentEventRepository.Update(existing, studentEvent);

            return NoContent();
        }

        [HttpDelete("{studentId}/{eventId}")]
        public async Task<IActionResult> Delete(int studentId, int eventId)
        {
            var studentEvent = await _studentEventRepository.GetByIds(studentId, eventId);
            if (studentEvent == null) return NotFound();

            await _studentEventRepository.Delete(studentEvent);

            return NoContent();
        }
    }
}
