using EFCore_API.Model;
using EFCore_API.Repository.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EFCore_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffEventController : ControllerBase
    {
        private readonly IStaffEventRepository _staffEventRepository;

        public StaffEventController(IStaffEventRepository staffEventRepository)
        {
            _staffEventRepository = staffEventRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _staffEventRepository.Get();

            if (result == null) return NotFound();

            return Ok(result);
        }

        [HttpGet("Projection")]
        public async Task<IActionResult> GetProjection()
        {
            var result = await _staffEventRepository.GetProjection();

            if (result == null) return NotFound();

            return Ok(result);
        }


        [HttpGet("{staffId}/{eventId}")]
        public async Task<IActionResult> Get(int staffId, int eventId)
        {
            var result = await _staffEventRepository.GetByIds(staffId, eventId);

            if (result == null) return NotFound();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(StaffEvent staffEvent)
        {
            await _staffEventRepository.Add(staffEvent);

            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update(int staffId, int eventId, StaffEvent staffEvent)
        {
            var existing = await _staffEventRepository.GetByIds(staffId, eventId);
            if (existing == null) return NotFound();

            await _staffEventRepository.Update(existing, staffEvent);

            return NoContent();
        }

        [HttpDelete("{staffId}/{eventId}")]
        public async Task<IActionResult> Delete(int staffId, int eventId)
        {
            var staffEvent = await _staffEventRepository.GetByIds(staffId, eventId);
            if (staffEvent == null) return NotFound();

            await _staffEventRepository.Delete(staffEvent);

            return NoContent();
        }
    }
}
