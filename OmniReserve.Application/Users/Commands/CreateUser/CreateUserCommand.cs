using MediatR;

namespace OmniReserve.Application.Users.Commands.CreateUser;

public record CreateUserCommand(
    string Name,
    string Email,
    string Password) : IRequest<Guid>; // O el tipo de retorno que ya tengas definido (ej. Unit, int, etc.)
