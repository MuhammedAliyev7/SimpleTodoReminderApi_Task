using System.ComponentModel.DataAnnotations;

namespace SimpleTodoReminderApi.Models;

public class CreateToDoItemDto
{
    [Required]
    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    [Required]
    [EmailAddress]
    public string UserEmail { get; set; } = null!;

    [Required]
    public DateTime ExpireDate { get; set; }
}