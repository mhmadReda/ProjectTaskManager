using MediatR;
using ProjectTaskManager.Application.Common;
using ProjectTaskManager.Application.DTOs;

namespace ProjectTaskManager.Application.Features.Tasks.Queries;

public record GetTaskByIdQuery(Guid Id) : IRequest<ApiResponse<TaskResponseDto>>;
