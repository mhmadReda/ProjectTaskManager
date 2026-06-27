using MediatR;
using ProjectTaskManager.Application.Common;
using ProjectTaskManager.Application.DTOs;
using ProjectTaskManager.Domain.Entities;

namespace ProjectTaskManager.Application.Features.Tasks.Commands;

public record UpdateTaskCommand(
    Guid Id,
    string Title,
    string Description,
    Domain.Entities.TaskStatus Status,
    DateTime DueDate,
    TaskPriority Priority
) : IRequest<ApiResponse<TaskResponseDto>>;
