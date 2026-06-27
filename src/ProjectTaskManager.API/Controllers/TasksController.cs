using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectTaskManager.Application.DTOs;
using ProjectTaskManager.Application.Features.Tasks.Commands;
using ProjectTaskManager.Application.Features.Tasks.Queries;

namespace ProjectTaskManager.API.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly IMediator _mediator;

    public TasksController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskRequestDto dto)
    {
        var command = new CreateTaskCommand(
            dto.Title,
            dto.Description,
            dto.DueDate,
            dto.Priority,
            dto.ProjectId);
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTaskRequestDto dto)
    {
        var command = new UpdateTaskCommand(
            id,
            dto.Title,
            dto.Description,
            dto.Status,
            dto.DueDate,
            dto.Priority);
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateTaskStatusRequestDto dto)
    {
        var command = new UpdateTaskStatusCommand(id, dto.Status);
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpGet("project/{projectId:guid}")]
    public async Task<IActionResult> GetByProject(Guid projectId)
    {
        var query = new GetTasksByProjectQuery(projectId);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var command = new DeleteTaskCommand(id);
        var result = await _mediator.Send(command);
        return Ok(result);
    }
}