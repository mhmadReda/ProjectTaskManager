using MediatR;
using ProjectTaskManager.Application.Common;
using ProjectTaskManager.Application.DTOs;

namespace ProjectTaskManager.Application.Features.Auth.Commands;

public record RegisterCommand(
    string Email,
    string Password,
    string FirstName,
    string LastName
) : IRequest<ApiResponse<AuthResponseDto>>;
