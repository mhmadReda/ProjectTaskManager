using MediatR;
using ProjectTaskManager.Application.Common;
using ProjectTaskManager.Application.DTOs;

namespace ProjectTaskManager.Application.Features.Tasks.Commands;

public record UpdateTaskStatusCommand(
    Guid Id,
    Domain.Entities.TaskStatus Status
) : IRequest<ApiResponse<TaskResponseDto>>;
