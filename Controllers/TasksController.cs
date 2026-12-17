using JWT8rab.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskEntity = JWT8rab.Models.Task;

namespace JWT8rab.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly KivalkinaBd8Context _db;

        public TasksController(KivalkinaBd8Context db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var login = User.Identity?.Name;
            var isAdmin = User.IsInRole("Admin");
            var tasks = _db.Tasks.AsQueryable();

            if (!isAdmin) tasks = tasks.Where(t => t.OwnerLogin == login);

            return Ok(await tasks.ToListAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var task = await _db.Tasks.FindAsync(id);
            if (task == null) return NotFound();

            if (!User.IsInRole("Admin") && task.OwnerLogin != User.Identity?.Name)
                return Forbid();

            return Ok(task);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] TaskDto request)
        {
            var task = new TaskEntity
            {
                Title = request.Title,
                Description = request.Description,
                OwnerLogin = User.Identity?.Name!,
                IsCompleted = false
            };

            _db.Tasks.Add(task);
            await _db.SaveChangesAsync();
            return Ok(task);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Put(int id, [FromBody] TaskDto request)
        {
            var task = await _db.Tasks.FindAsync(id);
            if (task == null) return NotFound();

            if (!User.IsInRole("Admin") && task.OwnerLogin != User.Identity?.Name)
                return Forbid();

            task.Title = request.Title;
            task.Description = request.Description;
            await _db.SaveChangesAsync();
            return Ok(task);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var task = await _db.Tasks.FindAsync(id);
            if (task == null) return NotFound();

            if (!User.IsInRole("Admin") && task.OwnerLogin != User.Identity?.Name)
                return Forbid();

            _db.Tasks.Remove(task);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }

    public record TaskDto(string Title, string Description);
}