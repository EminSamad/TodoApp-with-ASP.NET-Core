
using TodoApp.Models;
using TodoApp.DTOs;
namespace TodoApp.Services;

public interface ITodoService
{
    Task<List<TodoItem>> GetAllAsync();
    Task<TodoItem?> GetByIdAsync(int id);
    Task<TodoItem> CreateAsync(CreateTodoDto dto);
    Task UpdateAsync(int id, UpdateTodoDto dto);
    Task DeleteAsync(int id);
}