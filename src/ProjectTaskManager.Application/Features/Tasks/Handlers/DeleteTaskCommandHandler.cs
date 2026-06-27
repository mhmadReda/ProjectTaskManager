using MediatR;
using ProjectTaskManager.Application.Common;
using ProjectTaskManager.Application.Features.Tasks.Commands;
using ProjectTaskManager.Application.Interfaces;
using ProjectTaskManager.Domain.Interfaces;

namespace ProjectTaskManager.Application.Features.Tasks.Handlers;

public class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand, ApiResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public DeleteTaskCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<ApiResponse> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _unitOfWork.Tasks.GetTaskWithProjectAsync(request.Id);

        if (task == null)
        {
            throw new NotFoundException($"Task with ID {request.Id} not found.");
        }

        if (task.Project.UserId != _currentUserService.UserId && _currentUserService.Role != "Admin")
        {
            return ApiResponse.FailureResponse("You do not have permission to delete this task.");
        }

        await _unitOfWork.Tasks.DeleteAsync(task);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse.SuccessResponse("Task deleted successfully.");
    }
}
