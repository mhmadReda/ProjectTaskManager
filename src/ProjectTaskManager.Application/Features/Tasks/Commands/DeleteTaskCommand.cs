using MediatR;
using ProjectTaskManager.Application.Common;

namespace ProjectTaskManager.Application.Features.Tasks.Commands;

public record DeleteTaskCommand(Guid Id) : IRequest<ApiResponse>;
