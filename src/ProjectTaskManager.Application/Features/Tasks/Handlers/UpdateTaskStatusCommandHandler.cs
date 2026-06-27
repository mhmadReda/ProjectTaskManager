using MediatR;
using ProjectTaskManager.Application.Common;
using ProjectTaskManager.Application.DTOs;
using ProjectTaskManager.Application.Features.Tasks.Commands;
using ProjectTaskManager.Application.Interfaces;
using ProjectTaskManager.Domain.Interfaces;

namespace ProjectTaskManager.Application.Features.Tasks.Handlers;

public class UpdateTaskStatusCommandHandler : IRequestHandler<UpdateTaskStatusCommand, ApiResponse<TaskResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public UpdateTaskStatusCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<ApiResponse<TaskResponseDto>> Handle(UpdateTaskStatusCommand request, CancellationToken cancellationToken)
    {
        var task = await _unitOfWork.Tasks.GetTaskWithProjectAsync(request.Id);

        if (task == null)
        {
            throw new NotFoundException($"Task with ID {request.Id} not found.");
        }

        if (task.Project.UserId != _currentUserService.UserId && _currentUserService.Role != "Admin")
        {
            return ApiResponse<TaskResponseDto>.FailureResponse("You do not have permission to update this task.");
        }

        task.Status = request.Status;
        task.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Tasks.UpdateAsync(task);
        await _unitOfWork.SaveChangesAsync();

        var response = new TaskResponseDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status.ToString(),
            DueDate = task.DueDate,
            Priority = task.Priority.ToString(),
            ProjectId = task.ProjectId,
            ProjectName = task.Project.Name,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        };

        return ApiResponse<TaskResponseDto>.SuccessResponse(response, "Task status updated successfully.");
    }
}
