using EFCore_API.Model;
using EFCore_API.Repository.Interface;
using Microsoft.AspNetCore.Mvc;

namespace EFCore_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepository _studentRepository;

        public StudentController(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _studentRepository.Get();

            if (result == null) return NotFound();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _studentRepository.GetById(id);

            if (result == null) return NotFound();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Student student)
        {
            await _studentRepository.Add(student);

            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update(int id, Student student)
        {
            var existing = await _studentRepository.GetById(id);
            if (existing == null) return NotFound();

            await _studentRepository.Update(existing, student);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _studentRepository.GetById(id);
            if (student == null) return NotFound();

            await _studentRepository.Delete(student);

            return NoContent();
        }
    }
}
