using MediatR;
using ProjectTaskManager.Application.Common;
using ProjectTaskManager.Application.DTOs;

namespace ProjectTaskManager.Application.Features.Projects.Commands;

public record CreateProjectCommand(
    string Name,
    string Description
) : IRequest<ApiResponse<ProjectResponseDto>>;
