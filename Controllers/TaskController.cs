using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskApi.Models;

namespace TaskApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TaskController : ControllerBase
    {
        private static List<TaskItem> tasks = new List<TaskItem>()
        {
            new TaskItem{Id=1, Title="Learn .NET", Description="Practice Web API"}
        };

        // ADMIN + USER
        [HttpGet]
        [Authorize(Roles = "Admin,User")]
        public IActionResult GetTasks()
        {
            return Ok(tasks);
        }

        // USER + ADMIN
        [HttpPost]
        [Authorize(Roles = "User,Admin")]
        public IActionResult CreateTask(TaskItem task)
        {
            task.Id = tasks.Max(x => x.Id) + 1;
            tasks.Add(task);

            return Ok(task);
        }

        // ADMIN ONLY
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateTask(int id, TaskItem task)
        {
            var existing = tasks.FirstOrDefault(x => x.Id == id);

            if (existing == null)
                return NotFound();

            existing.Title = task.Title;
            existing.Description = task.Description;

            return NoContent();
        }

        // ADMIN ONLY
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteTask(int id)
        {
            var task = tasks.FirstOrDefault(x => x.Id == id);

            if (task == null)
                return NotFound();

            tasks.Remove(task);

            return NoContent();
        }
    }
}