using MediatR;
using ProjectTaskManager.Application.Common;
using ProjectTaskManager.Application.DTOs;
using ProjectTaskManager.Application.Features.Projects.Commands;
using ProjectTaskManager.Application.Interfaces;
using ProjectTaskManager.Domain.Entities;
using ProjectTaskManager.Domain.Interfaces;

namespace ProjectTaskManager.Application.Features.Projects.Handlers;

public class CreateProjectCommandHandler : IRequestHandler<CreateProjectCommand, ApiResponse<ProjectResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public CreateProjectCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<ApiResponse<ProjectResponseDto>> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return ApiResponse<ProjectResponseDto>.FailureResponse("User is not authenticated.");
        }

        var project = new Project
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            UserId = _currentUserService.UserId.Value,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Projects.AddAsync(project);
        await _unitOfWork.SaveChangesAsync();

        var response = new ProjectResponseDto
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            CreatedAt = project.CreatedAt,
            UserId = project.UserId,
            UserName = _currentUserService.Email ?? "Unknown",
            TaskCount = 0
        };

        return ApiResponse<ProjectResponseDto>.SuccessResponse(response, "Project created successfully.");
    }
}
