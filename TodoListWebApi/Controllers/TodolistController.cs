using Microsoft.AspNetCore.Mvc;
using TodoListShared.Models;
using TodoListWebApi.Services;

namespace TodoListWebapi.Controllers
{
    [Route("api/todolist")]
    public class TodolistController : ControllerBase
    {
        private readonly TodoListService _todoListService;

        public TodolistController(TodoListService todoListService)
        {
            _todoListService = todoListService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAsync()
        {
            var todoItems = await _todoListService.Get();
            if (todoItems == null)
            {
                return NotFound("No tasks found.");
            }
            return Ok(todoItems);
        }

        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] TaskItem taskItem)
        {
            if (taskItem == null) return BadRequest("Invalid task item.");
            await _todoListService.SaveList(taskItem);
            return Ok(taskItem);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutAsync(int id, [FromBody] TaskItem taskItem)
        {
            if (taskItem == null) return BadRequest("Invalid task item");
            await _todoListService.EditList(id, taskItem);
            return Ok(taskItem);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            await _todoListService.DeleteList(id);
            return Ok();
        }
    }

}
