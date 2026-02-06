using Microsoft.EntityFrameworkCore;
using TaskManagementApp.Data;
using TaskManagementApp.Models;
using TaskManagementApp.Services.Interfaces;

namespace TaskManagementApp.Services
{
    public class TaskService : ITaskService
    {

        private readonly TaskDbContext _context;

        public TaskService(TaskDbContext taskDbContext)
        {
            _context = taskDbContext;
        }

        public async Task<IEnumerable<TaskItem>> GetAllTasksAsync()
        {
            var data = await _context.Tasks
                                 .OrderByDescending(t => t.CreatedOn)
                                 .ToListAsync();
            return data;
        }

        public async Task<TaskItem?> GetTaskByIdAsync(Guid id)
        {
            var data = await _context.Tasks.FirstOrDefaultAsync(x => x.TaskId == id);
            return data;
        }

        public async Task AddTaskAsync(TaskItem task)
        {
            
            await _context.Tasks.AddAsync(task);

            await _context.SaveChangesAsync();
        }

        public async Task UpdateTaskAsync(TaskItem task)
        {
            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();
        }

        


    }
}
