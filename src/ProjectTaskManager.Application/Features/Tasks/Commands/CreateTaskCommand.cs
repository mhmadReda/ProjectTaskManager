using MediatR;
using ProjectTaskManager.Application.Common;
using ProjectTaskManager.Application.DTOs;
using ProjectTaskManager.Domain.Entities;

namespace ProjectTaskManager.Application.Features.Tasks.Commands;

public record CreateTaskCommand(
    string Title,
    string Description,
    DateTime DueDate,
    TaskPriority Priority,
    Guid ProjectId
) : IRequest<ApiResponse<TaskResponseDto>>;
