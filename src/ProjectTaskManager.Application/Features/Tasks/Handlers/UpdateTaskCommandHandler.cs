using MediatR;
using ProjectTaskManager.Application.Common;
using ProjectTaskManager.Application.DTOs;
using ProjectTaskManager.Application.Features.Tasks.Commands;
using ProjectTaskManager.Application.Interfaces;
using ProjectTaskManager.Domain.Interfaces;

namespace ProjectTaskManager.Application.Features.Tasks.Handlers;

public class UpdateTaskCommandHandler : IRequestHandler<UpdateTaskCommand, ApiResponse<TaskResponseDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public UpdateTaskCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<ApiResponse<TaskResponseDto>> Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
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

        task.Title = request.Title;
        task.Description = request.Description;
        task.Status = request.Status;
        task.DueDate = request.DueDate;
        task.Priority = request.Priority;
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

        return ApiResponse<TaskResponseDto>.SuccessResponse(response, "Task updated successfully.");
    }
}
