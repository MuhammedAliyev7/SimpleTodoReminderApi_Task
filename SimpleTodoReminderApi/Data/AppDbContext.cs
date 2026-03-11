using Microsoft.EntityFrameworkCore;
using SimpleTodoReminderApi.Models;
using System.Collections.Generic;

namespace SimpleTodoReminderApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<ToDoItem> ToDoItems => Set<ToDoItem>();
}