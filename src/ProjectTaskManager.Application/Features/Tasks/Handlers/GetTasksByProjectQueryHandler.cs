using MediatR;
using ProjectTaskManager.Application.Common;
using ProjectTaskManager.Application.DTOs;
using ProjectTaskManager.Application.Features.Tasks.Queries;
using ProjectTaskManager.Application.Interfaces;
using ProjectTaskManager.Domain.Interfaces;

namespace ProjectTaskManager.Application.Features.Tasks.Handlers;

public class GetTasksByProjectQueryHandler : IRequestHandler<GetTasksByProjectQuery, ApiResponse<List<TaskResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetTasksByProjectQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<ApiResponse<List<TaskResponseDto>>> Handle(GetTasksByProjectQuery request, CancellationToken cancellationToken)
    {
        var project = await _unitOfWork.Projects.GetByIdAsync(request.ProjectId);

        if (project == null)
        {
            throw new NotFoundException($"Project with ID {request.ProjectId} not found.");
        }

        if (project.UserId != _currentUserService.UserId && _currentUserService.Role != "Admin")
        {
            return ApiResponse<List<TaskResponseDto>>.FailureResponse("You do not have permission to view tasks for this project.");
        }

        var tasks = await _unitOfWork.Tasks.GetTasksByProjectIdAsync(request.ProjectId);

        var response = tasks.Select(t => new TaskResponseDto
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
        }).ToList();

        return ApiResponse<List<TaskResponseDto>>.SuccessResponse(response);
    }
}
