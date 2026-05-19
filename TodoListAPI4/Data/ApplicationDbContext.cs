using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using TodoListAPI4.Entity;

namespace TodoListAPI4.Data
{
    public class ApplicationDbContext:DbContext
    {
       
            public ApplicationDbContext
                (DbContextOptions<ApplicationDbContext> options)
                : base(options)
            {

            }

            public DbSet<TodoItem> Todos { get; set; }
        
    }
}
