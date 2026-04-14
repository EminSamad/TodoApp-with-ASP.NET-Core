using Microsoft.AspNetCore.Mvc;
using TodoApp.Services; 
using TodoApp.Models;
using TodoApp.DTOs;
using TodoApp.Exceptions;    
namespace TodoApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoController : ControllerBase
{
    private readonly ITodoService _service;

    public TodoController(ITodoService service)
    {
        _service = service;
    }

    [HttpGet]
    public Task<List<TodoItem>> GetAll()
    {
        return _service.GetAllAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TodoItem>> GetById(int id)   
    {
        var item = await _service.GetByIdAsync(id);
        if (item is null)
            return NotFound();
        return item;
    }

    [HttpPost]
    public async Task<ActionResult<TodoItem>> Create(CreateTodoDto dto)     
    {
        var item = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateTodoDto dto)
    {
        try
        {
            await _service.UpdateAsync(id, dto);
            return NoContent();
        }
        catch (TodoNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
        catch (TodoNotFoundException)
        {
            return NotFound();
        }
    }   

}

