using Microsoft.EntityFrameworkCore;
using TodoListShared.Models;
using TodoListWebApi.Models;

namespace TodoListWebApi.Services
{
    public class TodoListService
    {
        private readonly TodoDBContext _context;

        public TodoListService(TodoDBContext context)
        {
            _context = context;
        }

        //Show
        public async Task<List<TaskItem>> Get()
        {
            return await _context.TaskItems.ToListAsync();
        }

        public async Task<TaskItem> GetById(int id)
        {
            return await _context.TaskItems.FindAsync(id);
        }

        //Save
        public async Task SaveList(TaskItem taskItem)
        {
            _context.TaskItems.Add(taskItem);
            await _context.SaveChangesAsync();
        }

        //Edit 
        public async Task EditList(int id, TaskItem tasKItem)
        {
            var existingTask = await _context.TaskItems.FindAsync(id);

            if (existingTask != null)
            {

                existingTask.Title = tasKItem.Title;
                existingTask.ParentId = tasKItem.ParentId;
                existingTask.IsCompleted = tasKItem.IsCompleted;
                existingTask.Date = tasKItem.Date;
                existingTask.Time = tasKItem.Time;

                _context.TaskItems.Update(existingTask);
                await _context.SaveChangesAsync();
            }
        }

        //Delete
        public async Task DeleteList(int id)
        {
            var taskToDelete = await _context.TaskItems.FindAsync(id);
            if (taskToDelete != null)
            {
                _context.TaskItems.Remove(taskToDelete);
                await _context.SaveChangesAsync();
            }
        }
    }
}
