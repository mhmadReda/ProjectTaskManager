using MediatR;
using ProjectTaskManager.Application.Common;
using ProjectTaskManager.Application.Features.Projects.Commands;
using ProjectTaskManager.Application.Interfaces;
using ProjectTaskManager.Domain.Interfaces;

namespace ProjectTaskManager.Application.Features.Projects.Handlers;

public class DeleteProjectCommandHandler : IRequestHandler<DeleteProjectCommand, ApiResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public DeleteProjectCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<ApiResponse> Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await _unitOfWork.Projects.GetByIdAsync(request.Id);

        if (project == null)
        {
            throw new NotFoundException($"Project with ID {request.Id} not found.");
        }

        if (project.UserId != _currentUserService.UserId && _currentUserService.Role != "Admin")
        {
            return ApiResponse.FailureResponse("You do not have permission to delete this project.");
        }

        await _unitOfWork.Projects.DeleteAsync(project);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse.SuccessResponse("Project deleted successfully.");
    }
}
