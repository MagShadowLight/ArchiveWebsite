using ArchiveWebsite_Server.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ArchiveWebsite_Server.Controllers;

public abstract class Controller<T> : ControllerBase where T : class
{
    protected readonly IArchiveRepository<T> _repository;

    protected Controller(IArchiveRepository<T> repository)
    {
        _repository = repository;
    }
    [HttpGet]
    public virtual async Task<ActionResult<IEnumerable<T>>> GetAll()
    {
        return Ok(await _repository.GetAllAsync());
    }
    [HttpGet("{id}")]
    public virtual async Task<ActionResult<T>> GetById(Guid id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null)
        {
            return NotFound();
        }
        return Ok(entity);
    }
    [HttpPut("{id}")]
    public virtual async Task<ActionResult<T>> Update(Guid id, T entity)
    {
        var idValue = GetId(entity);
        if (id != (Guid)idValue!)
        {
            return BadRequest();
        }
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }
        
        _repository.Update(entity);
        
        try
        {
            await _repository.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            if (! await Exists(id))
            {
                return NotFound();
            }

            return Conflict();
        }
        return NoContent();
    }

    [HttpPost]
    public virtual async Task<ActionResult<T>> Post(T entity)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }
        await _repository.AddAsync(entity);
        await _repository.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = GetId(entity) }, entity);
    }

    [HttpDelete("{id}")]
    public virtual async Task<IActionResult> Delete(Guid id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null)
        {
            return NotFound();
        }

        _repository.Delete(entity);
        await _repository.SaveChangesAsync();

        return NoContent();
    }
    
    protected async Task<bool> Exists(Guid id)
    {
        return await _repository.Exists(id);
    }

    protected virtual object? GetId(T entity)
    {
        return typeof(T).GetProperty("Id")?.GetValue(entity);
    }
}