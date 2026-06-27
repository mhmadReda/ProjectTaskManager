using MediatR;
using ProjectTaskManager.Application.Common;

namespace ProjectTaskManager.Application.Features.Projects.Commands;

public record DeleteProjectCommand(Guid Id) : IRequest<ApiResponse>;
