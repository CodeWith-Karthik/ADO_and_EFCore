using EFCore_API.Model;
using EFCore_API.Repository.Interface;
using Microsoft.AspNetCore.Mvc;

namespace EFCore_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffController : ControllerBase
    {
        private readonly IStaffRepository _staffRepository;

        public StaffController(IStaffRepository staffRepository)
        {
            _staffRepository = staffRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _staffRepository.Get();

            if (result == null) return NotFound();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _staffRepository.GetById(id);

            if (result == null) return NotFound();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Staff staff)
        {
            await _staffRepository.Add(staff);

            return Ok();
        }

        [HttpPost("Bulk")]
        public async Task<IActionResult> CreateBulk(List<Staff> staffs)
        {
            await _staffRepository.AddBulk(staffs);

            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update(int id, Staff staff)
        {
            var existing = await _staffRepository.GetById(id);
            if (existing == null) return NotFound();

            await _staffRepository.Update(existing, staff);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var staff = await _staffRepository.GetById(id);
            if (staff == null) return NotFound();

            await _staffRepository.Delete(staff);

            return NoContent();
        }
    }
}
