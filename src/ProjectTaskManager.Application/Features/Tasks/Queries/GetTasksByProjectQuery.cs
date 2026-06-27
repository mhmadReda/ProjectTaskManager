using MediatR;
using ProjectTaskManager.Application.Common;
using ProjectTaskManager.Application.DTOs;

namespace ProjectTaskManager.Application.Features.Tasks.Queries;

public record GetTasksByProjectQuery(Guid ProjectId) : IRequest<ApiResponse<List<TaskResponseDto>>>;
