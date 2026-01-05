using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _db;

        public TasksController(AppDbContext db)
        {
            _db = db;
        }

        // GET: api/tasks
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetAll()
        {
            var tasks = await _db.Tasks.AsNoTracking().ToListAsync();
            return Ok(tasks);
        }

        // GET: api/tasks/pending-priority5
        [HttpGet("pending-priority5")]
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetPendingPriority5()
        {
            var tasks = await _db.Tasks
                .AsNoTracking()
                .Where(t => !t.IsHandled && t.Priority == 5)
                .ToListAsync();

            return Ok(tasks);
        }

        // GET: api/tasks/{id}
        [HttpGet("{id:int}", Name = "GetTaskById")]
        public async Task<ActionResult<TaskItem>> GetById(int id)
        {
            var task = await _db.Tasks.FindAsync(id);
            if (task == null) return NotFound();
            return Ok(task);
        }

        // POST: api/tasks
        [HttpPost]
        public async Task<ActionResult<TaskItem>> Create([FromBody] TaskItem task)
        {
            if (task == null) return BadRequest();

            task.Id = 0;
            task.CreatedAt = DateTime.UtcNow;

            _db.Tasks.Add(task);
            await _db.SaveChangesAsync();

            return CreatedAtRoute("GetTaskById", new { id = task.Id }, task);
        }
    }
}