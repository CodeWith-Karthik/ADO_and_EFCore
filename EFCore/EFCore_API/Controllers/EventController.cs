using EFCore_API.Model;
using EFCore_API.Repository.Interface;
using Microsoft.AspNetCore.Mvc;

namespace EFCore_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventController : ControllerBase
    {
        private readonly IEventRepository _eventRepository;

        public EventController(IEventRepository eventRepository)
        {
            _eventRepository = eventRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _eventRepository.Get();

            if (result == null) return NotFound();

            return Ok(result);
        }

        [HttpGet("Staff")]
        public async Task<IActionResult> GetStaff()
        {
            var result = await _eventRepository.GetStaff();

            if (result == null) return NotFound();

            return Ok(result);
        }

        [HttpGet("Students")]
        public async Task<IActionResult> GetStudent()
        {
            var result = await _eventRepository.GetStudent();

            if (result == null) return NotFound();

            return Ok(result);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _eventRepository.GetById(id);

            if (result == null) return NotFound();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Event eventObj)
        {
            await _eventRepository.Add(eventObj);

            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update(int id, Event eventObj)
        {
            var existing = await _eventRepository.GetById(id);
            if (existing == null) return NotFound();

            await _eventRepository.Update(existing, eventObj);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var eventObj = await _eventRepository.GetById(id);
            if (eventObj == null) return NotFound();

            await _eventRepository.Delete(eventObj);

            return NoContent();
        }
    }
}
