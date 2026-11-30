using Microsoft.AspNetCore.Mvc;
using SmartCampusPortal.Data;
using SmartCampusPortal.Models;

namespace SmartCampusPortal.Controllers
{
    [ApiController]
    [Route("api/requests")]
    public class RequestsApiController : ControllerBase
    {
        private readonly ServiceRequestRepository _repository;

        public RequestsApiController(ServiceRequestRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ServiceRequest>>> GetAll([FromQuery] string? search, [FromQuery] string? status)
        {
            return Ok(await _repository.GetAllAsync(search, status));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ServiceRequest>> GetById(int id)
        {
            var item = await _repository.GetByIdAsync(id);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpPost]
        public async Task<ActionResult<ServiceRequest>> Create([FromBody] ServiceRequest request)
        {
            var id = await _repository.CreateAsync(request);
            var created = await _repository.GetByIdAsync(id);
            return CreatedAtAction(nameof(GetById), new { id }, created);
        }

        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> PatchStatus(int id, [FromBody] StatusUpdateDto dto)
        {
            var ok = await _repository.UpdateStatusAsync(id, dto.Status);
            return ok ? Ok(new { id, dto.Status }) : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            return await _repository.DeleteAsync(id) ? NoContent() : NotFound();
        }
    }

    public record StatusUpdateDto(string Status);
}
