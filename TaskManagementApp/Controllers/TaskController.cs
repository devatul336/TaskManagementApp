using Microsoft.AspNetCore.Mvc;
using TaskManagementApp.Models;
using TaskManagementApp.Services.Interfaces;

namespace TaskManagementApp.Controllers
{
    [ApiExplorerSettings(IgnoreApi = true)]
    public class TaskController : Controller
    {

        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }
     


        public async Task<IActionResult> Index()
        {
            var data = await _taskService.GetAllTasksAsync();
            return View(data);
        }


        [HttpGet("GetAllTasks")]
        public async Task<IActionResult> GetAllTasks()
        {
            var data = await _taskService.GetAllTasksAsync();
            return View("Index", data);
        }


        [HttpGet("GetTaskById")]
        public async Task<IActionResult> GetTaskById(Guid id)
        {
            var data = await _taskService.GetTaskByIdAsync(id);
            if (data == null)
                return NotFound();

            return View("Edit", data);
        }


        [HttpGet("Create")]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost("AddTask")]
        public async Task<IActionResult> AddTask(TaskItem task)
        {
            if (!ModelState.IsValid)
                return View("Create", task);

            task.TaskId = Guid.NewGuid();
            task.CreatedBy = "System";

            await _taskService.AddTaskAsync(task);
            return RedirectToAction(nameof(GetAllTasks));
        }







        [HttpPost("UpdateTask")]
        public async Task<IActionResult> UpdateTask(TaskItem task)
        {
            if (!ModelState.IsValid)
                return View("Edit", task);

            task.UpdatedBy = "System";

            await _taskService.UpdateTaskAsync(task);
            return RedirectToAction(nameof(GetAllTasks));
        }
    }
}
