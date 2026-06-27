using MediatR;
using ProjectTaskManager.Application.Common;
using ProjectTaskManager.Application.DTOs;

namespace ProjectTaskManager.Application.Features.Projects.Queries;

public record GetProjectByIdQuery(Guid Id) : IRequest<ApiResponse<ProjectDetailResponseDto>>;
