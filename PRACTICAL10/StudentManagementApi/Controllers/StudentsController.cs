using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using StudentManagementApi.Data;
using StudentManagementApi.Models;

namespace StudentManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly StudentRepository _repository;

        public StudentsController(StudentRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetAll([FromQuery] string? search)
        {
            var students = await _repository.GetAllAsync(search);
            return Ok(students);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Student>> GetById(int id)
        {
            var student = await _repository.GetByIdAsync(id);
            return student == null ? NotFound(new { message = $"Student #{id} not found." }) : Ok(student);
        }

        [HttpPost]
        public async Task<ActionResult<Student>> Create([FromBody] Student student)
        {
            try
            {
                var created = await _repository.CreateAsync(student);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                return Conflict(new { message = "A student with this Student ID already exists." });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Student student)
        {
            try
            {
                var updated = await _repository.UpdateAsync(id, student);
                return updated ? Ok(student) : NotFound(new { message = $"Student #{id} not found." });
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                return Conflict(new { message = "Another student already uses this Student ID." });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repository.DeleteAsync(id);
            return deleted ? NoContent() : NotFound(new { message = $"Student #{id} not found." });
        }
    }
}
