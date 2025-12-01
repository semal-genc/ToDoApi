using Microsoft.AspNetCore.Mvc;
using ToDoApi.Models;
using ToDoApi.Services;

namespace ToDoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ToDoController : ControllerBase
    {
        private readonly IToDoService _service;

        public ToDoController(IToDoService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var toDo = _service.GetAll();
            return Ok(toDo);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var toDo = _service.GetById(id);
            if (toDo == null) return NotFound();

            return Ok(toDo);
        }

        [HttpPost]
        public IActionResult Create([FromBody] ToDo toDo)
        {
            toDo.Title = toDo.Title.Trim();

            if (string.IsNullOrWhiteSpace(toDo.Title))
                return BadRequest("Title is required");

            var added = _service.Add(toDo);
            return CreatedAtAction(nameof(GetById), new { id = added.Id }, added);
        }

        [HttpPut("{id}")]
        public IActionResult Update([FromBody] ToDo toDo, int id)
        {
            toDo.Title = toDo.Title.Trim();

            if (string.IsNullOrWhiteSpace(toDo.Title))
                return BadRequest("Title is required");

            var updated = _service.Update(id, toDo);
            if (updated == null) return NotFound();

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _service.Delete(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}