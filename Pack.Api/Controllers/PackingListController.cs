using Microsoft.AspNetCore.Mvc;
using Pack.Application.Commands;
using Pack.Application.Commands.Handlers;
using Pack.Application.Queries;
using Pack.Shared.Abstractions.Commands;
using Pack.Shared.Abstractions.Queries;

namespace Pack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PackingListController : BaseController
{
    private readonly IQueryDispatcher _queryDispatcher;
    private readonly ICommandDispatcher _commandDispatcher;

    public PackingListController(IQueryDispatcher queryDispatcher, ICommandDispatcher commandDispatcher)
    {
        _queryDispatcher = queryDispatcher;
        _commandDispatcher = commandDispatcher;
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetAsync([FromRoute] GetPackingList query)
    {
        var result = await _queryDispatcher.DispatchAsync(query);
        return OkOrNotFound(result);
    }
    
    [HttpGet]
    public async Task<IActionResult> SearchAsync([FromQuery] SearchPackingList query)
    {
        var result = await _queryDispatcher.DispatchAsync(query);
        return OkOrNotFound(result);
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] CreatePackingListWithItems command)
    {
        await _commandDispatcher.DispatchAsync(command);
        return CreatedAtAction(nameof(GetAsync), new { id = command.Id }, null);
    }
    
    [HttpPost]
    [Route("{packingListId:guid}/items")]
    public async Task<IActionResult> UpdateAsync([FromBody] AddPackingItem command)
    {
        await _commandDispatcher.DispatchAsync(command);
        return Ok();
    }
    
    [HttpPut]
    [Route("{packingListId:guid}/items/{name}/pack")]
    public async Task<IActionResult> PutAsync([FromBody] PackItem command)
    {
        await _commandDispatcher.DispatchAsync(command);
        return Ok();
    }
    
    [HttpDelete("{packingListId}/items/{name}")]
    public async Task<IActionResult> DeleteAsync([FromBody] RemovePackingItem command)
    {
        await _commandDispatcher.DispatchAsync(command);
        return NoContent();
    }
    
    [HttpDelete("{id:Guid}")]
    public async Task<IActionResult> DeleteAsync([FromBody] DeletePackingList command)
    {
        await _commandDispatcher.DispatchAsync(command);
        return NoContent();
    }
}