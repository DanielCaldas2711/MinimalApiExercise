using Microsoft.EntityFrameworkCore;
using MinimalApiExercise.Models.Domain;

namespace MinimalApiExercise.Data
{
    public class TodoDb : DbContext
    {
        public TodoDb(DbContextOptions<TodoDb> options)
            : base(options) { }

        public DbSet<Todo> Todos => Set<Todo>();
    }
}
