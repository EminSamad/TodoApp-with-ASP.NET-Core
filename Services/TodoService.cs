using TodoApp.Models;
using TodoApp.Repositories;
using TodoApp.Exceptions;
using TodoApp.DTOs;

namespace TodoApp.Services;

public class TodoService : ITodoService
{
    private readonly ITodoRepository _repository;

    public TodoService(ITodoRepository repository)
    {
        _repository = repository;
    }

    public Task<List<TodoItem>> GetAllAsync()
    {
        return _repository.GetAllAsync();
    }

    public Task<TodoItem?> GetByIdAsync(int id)
    {
        return _repository.GetByIdAsync(id);
    }

    public async Task<TodoItem> CreateAsync(CreateTodoDto dto)
{
    var item = new TodoItem
    {
        Title = dto.Title,
        Description = dto.Description
    };
    return await _repository.CreateAsync(item);
}

   public async Task UpdateAsync(int id, UpdateTodoDto dto)
{
    var item = await _repository.GetByIdAsync(id);
    if (item is null)
        throw new TodoNotFoundException(id);

    item.Title = dto.Title;
    item.Description = dto.Description;
    item.IsCompleted = dto.IsCompleted;
    await _repository.UpdateAsync(item);
}

    public Task DeleteAsync(int id)
    {
        return _repository.DeleteAsync(id);
    }
}