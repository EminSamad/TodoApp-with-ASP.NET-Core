
namespace TodoApp.Exceptions;

public class TodoNotFoundException : Exception
{
    public TodoNotFoundException(int todoId)
        : base($"Todo item with ID {todoId} not found.")
    {
    }
}