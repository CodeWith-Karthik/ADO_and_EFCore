using ADO_NET_API.Model;
using ADO_NET_API.Repository;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ADO_NET_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentRepository _departmentRepository;

        public DepartmentController(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _departmentRepository.Get();

            if (result == null) return NotFound();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _departmentRepository.GetById(id);

            if (result == null) return NotFound();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Department department)
        {
            await _departmentRepository.Add(department);

            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update(int id, Department department)
        {
            var existing = await _departmentRepository.GetById(id);
            if (existing == null) return NotFound();

            await _departmentRepository.Update(department);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _departmentRepository.GetById(id);
            if (existing == null) return NotFound();

            await _departmentRepository.Delete(id);

            return NoContent();
        }
    }
}
