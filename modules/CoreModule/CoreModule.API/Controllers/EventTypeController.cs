using Microsoft.AspNetCore.Mvc;
using CoreModule.Application.Contracts;
using CoreModule.Application.DTOs.EventType;

namespace CoreModule.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EventTypeController : ControllerBase
{
    private readonly IEventTypeAppService _EventTypeAppService;
    public EventTypeController(IEventTypeAppService EventTypeAppService)
    {
        _EventTypeAppService = EventTypeAppService;
    }
    // GET: api/<EventTypeController>
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var result = await _EventTypeAppService.GetAllAsync();

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var result = await _EventTypeAppService.GetByIdAsync(id);

        return Ok(result);
    }

    // POST api/<EventTypeController>
    [HttpPost]
    public async Task<IActionResult> Create( CreateUpdateEventTypeDto createUpdateEventType)
    {
        var reuslt =  await _EventTypeAppService.CreateAsync(createUpdateEventType);

        return Ok(reuslt);

    }

    // PUT api/<EventTypeController>/
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] CreateUpdateEventTypeDto createUpdateEventType)
    {
        var result =  await _EventTypeAppService.UpdateAsync(createUpdateEventType, id );

        return Ok(result);

    }

    // DELETE api/<EventTypeController>/
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result =  await _EventTypeAppService.DeleteAsync(id);

        return Ok(result);
    }
}