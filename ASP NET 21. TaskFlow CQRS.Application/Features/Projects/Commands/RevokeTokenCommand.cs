using MediatR;

namespace ASP_NET_21._TaskFlow_CQRS.Application.Features.Auth.Commands;

public record RevokeTokenCommand(string UserId) : IRequest<bool>;