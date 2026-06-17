using MinimalApiExercise.Models.Domain;

namespace MinimalApiExercise.Models.DTOs
{
    public class TodoCreateDTO
    {
        public string? Name { get; set; }

        public bool IsComplete { get; set; }

        public TodoCreateDTO() { }

        public TodoCreateDTO(Todo todoItem) => (Name, IsComplete) = (todoItem.Name, todoItem.IsComplete);
    }
}
