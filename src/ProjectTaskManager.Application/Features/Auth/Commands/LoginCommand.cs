using MediatR;
using ProjectTaskManager.Application.Common;
using ProjectTaskManager.Application.DTOs;

namespace ProjectTaskManager.Application.Features.Auth.Commands;

public record LoginCommand(
    string Email,
    string Password
) : IRequest<ApiResponse<AuthResponseDto>>;
