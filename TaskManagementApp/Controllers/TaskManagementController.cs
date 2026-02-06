using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManagementApp.Models;
using TaskManagementApp.Services;
using TaskManagementApp.Services.Interfaces;

namespace TaskManagementApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskManagementController : ControllerBase
    {
        private readonly ITaskService _services;

        public TaskManagementController(ITaskService taskService)
        {
            _services = taskService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTasks()
        {
            var data = await _services.GetAllTasksAsync();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTaskById(Guid id)
        {
            var data = await _services.GetTaskByIdAsync(id);
            if (data == null)
                return NotFound();

            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> AddTask([FromBody] TaskItem task)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _services.AddTaskAsync(task);
            return Ok(new { message = "Task created successfully" });
        }

        [HttpPut]
        public async Task<IActionResult> UpdateTask([FromBody] TaskItem task)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _services.UpdateTaskAsync(task);
            return Ok(new { message = "Task updated successfully" });
        }
    }

}
