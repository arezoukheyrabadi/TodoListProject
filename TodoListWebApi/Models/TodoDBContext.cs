using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using TodoListShared.Models;

namespace TodoListWebApi.Models
{
    public class TodoDBContext : DbContext
    {

        public TodoDBContext(DbContextOptions<TodoDBContext> options) : base(options)
        {

        }
        public DbSet<TaskItem> TaskItems { get; set; }
        public DbSet<TaskFile> TaskFiles { get; set; }
    }
}
