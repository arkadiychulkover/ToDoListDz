using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ToDoListDz.Models;

namespace ToDoListDz.Data
{
    public class ToDoListDzContext : DbContext
    {
        public ToDoListDzContext (DbContextOptions<ToDoListDzContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = default!;
        public DbSet<ToDo> ToDos { get; set; } = default!;
    }
}
