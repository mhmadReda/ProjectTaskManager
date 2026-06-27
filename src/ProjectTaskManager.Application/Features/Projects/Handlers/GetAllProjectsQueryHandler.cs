using MediatR;
using ProjectTaskManager.Application.Common;
using ProjectTaskManager.Application.DTOs;
using ProjectTaskManager.Application.Features.Projects.Queries;
using ProjectTaskManager.Application.Interfaces;
using ProjectTaskManager.Domain.Interfaces;

namespace ProjectTaskManager.Application.Features.Projects.Handlers;

public class GetAllProjectsQueryHandler : IRequestHandler<GetAllProjectsQuery, ApiResponse<List<ProjectResponseDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetAllProjectsQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<ApiResponse<List<ProjectResponseDto>>> Handle(GetAllProjectsQuery request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return ApiResponse<List<ProjectResponseDto>>.FailureResponse("User is not authenticated.");
        }

        IEnumerable<Domain.Entities.Project> projects;

        if (_currentUserService.Role == "Admin")
        {
            projects = await _unitOfWork.Projects.GetAllAsync();
        }
        else
        {
            projects = await _unitOfWork.Projects.GetProjectsByUserIdAsync(_currentUserService.UserId.Value);
        }

        var response = projects.Select(p => new ProjectResponseDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt,
            UserId = p.UserId,
            UserName = p.User?.Email ?? "Unknown",
            TaskCount = p.Tasks?.Count ?? 0
        }).ToList();

        return ApiResponse<List<ProjectResponseDto>>.SuccessResponse(response);
    }
}
