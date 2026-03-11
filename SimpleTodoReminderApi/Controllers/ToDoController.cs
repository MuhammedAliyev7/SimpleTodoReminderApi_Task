using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleTodoReminderApi.Data;
using SimpleTodoReminderApi.Models;

namespace SimpleTodoReminderApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ToDoController : ControllerBase
{
    private readonly AppDbContext _db;

    public ToDoController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost("AddItem")]
    public async Task<IActionResult> AddItem(CreateToDoItemDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (dto.ExpireDate <= DateTime.UtcNow)
            return BadRequest("ExpireDate future time olmalidir.");

        var item = new ToDoItem
        {
            Title = dto.Title,
            Description = dto.Description,
            UserEmail = dto.UserEmail,
            ExpireDate = dto.ExpireDate,
            ReminderSent = false
        };

        _db.ToDoItems.Add(item);
        await _db.SaveChangesAsync();

        return Ok(item);
    }

    [HttpGet("GetAll")]
    public async Task<IActionResult> GetAll()
    {
        var items = await _db.ToDoItems.OrderBy(x => x.ExpireDate).ToListAsync();
        return Ok(items);
    }
}