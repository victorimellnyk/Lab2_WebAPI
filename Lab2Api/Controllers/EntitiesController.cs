using System.ComponentModel.DataAnnotations;
using Lab2Api.DTOs;
using Lab2Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lab2Api.Controllers;

[ApiController]
[Route("api/v1/entities")]
public class EntitiesController : ControllerBase
{
private readonly IEntityService _service;

public EntitiesController(IEntityService service)
{
    _service = service;
}

[HttpPost]
public async Task<IActionResult> Create(
    [FromBody] CreateEntityDto dto)
{
    try
    {
        var result = await _service.CreateAsync(dto);

        return Created(
            $"/api/v1/entities/{result.Id}",
            result);
    }
    catch (ArgumentException ex)
    {
        return BadRequest(new
        {
            error = ex.Message
        });
    }
}
[HttpGet]
public async Task<IActionResult> GetAll(
[FromQuery] int page = 1,
[FromQuery] int pageSize = 10,
[FromQuery] string? search = null)
{
var result = await _service.GetAllAsync(
page, pageSize, search);

return Ok(result);
}
[HttpPut("{id}")]
[ProducesResponseType(typeof(EntityResponseDto), 200)]
[ProducesResponseType(400)]
[ProducesResponseType(404)]
public async Task<IActionResult> Update(
int id,
[FromBody] UpdateEntityDto dto)
{
if (!ModelState.IsValid)
{
return BadRequest(ModelState);
}

try
{
    var result = await _service.UpdateAsync(id, dto);
    return Ok(result);
}
catch (KeyNotFoundException)
{
    return NotFound(new
    {
        message = $"Entity with ID {id} not found"
    });
}
catch (ArgumentException ex)
{
    return BadRequest(new
    {
        message = ex.Message
    });
}
}
/// <summary>
/// Видаляє існуючий запис за його ідентифікатором.
/// </summary>
/// <param name="id">Ідентифікатор запису, який необхідно видалити.</param>
/// <returns>Результат видалення запису.</returns>
/// <response code="204">Сутність успішно видалено.</response>
/// <response code="400">Передано некоректний ідентифікатор запису.</response>
/// <response code="404">Запис із указаним ідентифікатором не знайдено.</response>
[HttpDelete("{id}")]
[ProducesResponseType(204)]
[ProducesResponseType(400)]
[ProducesResponseType(404)]
public async Task<IActionResult> Delete([FromRoute] int id)
{
    if (id <= 0)
    {
        return BadRequest(new
        {
            message = "Id must be greater than 0"
        });
    }

    try
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
    catch (KeyNotFoundException)
    {
        return NotFound(new
        {
            message = $"Entity with ID {id} not found"
        });
    }
    catch (ArgumentException ex)
    {
        return BadRequest(new
        {
            message = ex.Message
        });
    }
}
}