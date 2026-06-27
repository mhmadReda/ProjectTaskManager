using MediatR;
using ProjectTaskManager.Application.Common;
using ProjectTaskManager.Application.DTOs;

namespace ProjectTaskManager.Application.Features.Projects.Commands;

public record UpdateProjectCommand(
    Guid Id,
    string Name,
    string Description
) : IRequest<ApiResponse<ProjectResponseDto>>;
