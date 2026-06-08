using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly AppDbContext _context;

    public TasksController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/tasks
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoTask>>> GetTasks()
    {
        var tasks = await _context.Tasks.ToListAsync();
        return Ok(tasks);
    }

    // GET: api/tasks/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<TodoTask>> GetTask(Guid id)
    {
        if (id == Guid.Empty)
            return BadRequest("شناسه معتبر نیست.");

        var task = await _context.Tasks.FindAsync(id);

        if (task == null)
            return NotFound($"تسک با شناسه {id} یافت نشد.");

        return Ok(task);
    }

    // POST: api/tasks
    [HttpPost]
    public async Task<ActionResult<TodoTask>> PostTask([FromBody] TodoTask task)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (string.IsNullOrWhiteSpace(task.Title))
            return BadRequest("عنوان تسک الزامی است.");

        task.Id = Guid.NewGuid();

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        return Ok();
    }

    // PUT: api/tasks/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> PutTask(Guid id, [FromBody] TodoTask task)
    {
        if (id == Guid.Empty || id != task.Id)
            return BadRequest("شناسه در URL با بدنه درخواست مطابقت ندارد.");

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existingTask = await _context.Tasks.FindAsync(id);
        if (existingTask == null)
            return NotFound($"تسک با شناسه {id} یافت نشد.");

        _context.Entry(existingTask).CurrentValues.SetValues(task);

        await _context.SaveChangesAsync();

        return Ok();
    }

    // DELETE: api/tasks/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(Guid id)
    {
        if (id == Guid.Empty)
            return BadRequest("شناسه معتبر نیست.");

        var task = await _context.Tasks.FindAsync(id);
        if (task == null)
            return NotFound($"تسک با شناسه {id} یافت نشد.");

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();

        return Ok();
    }
}