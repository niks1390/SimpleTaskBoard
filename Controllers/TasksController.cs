using Microsoft.AspNetCore.Mvc;
using SimpleTaskBoard.src.SimpleTaskBoard.Core.Interfaces;
using SimpleTaskBoard.src.SimpleTaskBoard.Core.Models;
using System;
using System.Threading.Tasks;


namespace SimpleTaskBoard.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;


        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }


        [HttpPost]
        public async Task<IActionResult> Create(TaskItem task)
        {
            var created = await _taskService.CreateAsync(task);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var item = await _taskService.GetAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }


        [HttpGet("byColumn/{columnId}")]
        public async Task<IActionResult> GetByColumn(Guid columnId, [FromQuery] bool sort = false)
        {
            var tasks = await _taskService.GetByColumnAsync(columnId, sort);
            return Ok(tasks);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, TaskItem task)
        {
            if (id != task.Id) return BadRequest("ID mismatch");
            var updated = await _taskService.UpdateAsync(task);
            return Ok(updated);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _taskService.DeleteAsync(id);
            return NoContent();
        }


        [HttpPost("{id}/move")]
        public async Task<IActionResult> Move(Guid id, [FromQuery] Guid columnId, [FromQuery] int order)
        {
            await _taskService.MoveTaskAsync(id, columnId, order);
            return NoContent();
        }
    }
}