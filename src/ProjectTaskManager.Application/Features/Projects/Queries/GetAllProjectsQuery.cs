using MediatR;
using ProjectTaskManager.Application.Common;
using ProjectTaskManager.Application.DTOs;

namespace ProjectTaskManager.Application.Features.Projects.Queries;

public record GetAllProjectsQuery : IRequest<ApiResponse<List<ProjectResponseDto>>>;
