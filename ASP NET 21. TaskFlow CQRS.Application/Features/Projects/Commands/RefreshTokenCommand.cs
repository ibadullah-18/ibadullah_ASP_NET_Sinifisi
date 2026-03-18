using ASP_NET_21._TaskFlow_CQRS.Application.DTOs;
using ASP_NET_21._TaskFlow_CQRS.Application.Contracts;
using MediatR;

namespace ASP_NET_21._TaskFlow_CQRS.Application.Features.Auth.Commands;

public record RefreshTokenCommand(RefreshTokenRequest Request) : IRequest<AuthResponseDto>;