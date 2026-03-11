namespace SimpleTodoReminderApi.Models;

public class ToDoItem
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public string UserEmail { get; set; } = null!;
    public DateTime ExpireDate { get; set; }
    public bool ReminderSent { get; set; } = false;
}