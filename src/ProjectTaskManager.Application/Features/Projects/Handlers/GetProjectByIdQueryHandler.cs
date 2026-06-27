using MediatR;
using ProjectTaskManager.Application.Common;
using ProjectTaskManager.Application.DTOs;
using ProjectTaskManager.Application.Features.Projects.Queries;
using ProjectTaskManager.Application.Interfaces;
using ProjectTaskManager.Domain.Interfaces;

namespace ProjectTaskManager.Application.Features.Projects.Handlers;

public class GetProjectByIdQueryHandler : IRequestHandler<GetProjectByIdQuery, ApiResponse<ProjectDetailResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetProjectByIdQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<ApiResponse<ProjectDetailResponseDto>> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
    {
        var project = await _unitOfWork.Projects.GetProjectWithTasksAsync(request.Id);

        if (project == null)
        {
            throw new NotFoundException($"Project with ID {request.Id} not found.");
        }

        if (project.UserId != _currentUserService.UserId && _currentUserService.Role != "Admin")
        {
            return ApiResponse<ProjectDetailResponseDto>.FailureResponse("You do not have permission to view this project.");
        }

        var response = new ProjectDetailResponseDto
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            CreatedAt = project.CreatedAt,
            UpdatedAt = project.UpdatedAt,
            UserId = project.UserId,
            UserName = project.User?.Email ?? "Unknown",
            TaskCount = project.Tasks?.Count ?? 0,
            Tasks = project.Tasks?.Select(t => new TaskResponseDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status.ToString(),
                DueDate = t.DueDate,
                Priority = t.Priority.ToString(),
                ProjectId = t.ProjectId,
                ProjectName = project.Name,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt
            }).ToList() ?? new List<TaskResponseDto>()
        };

        return ApiResponse<ProjectDetailResponseDto>.SuccessResponse(response);
    }
}
