using MediatR;

namespace OmniReserve.Application.Users.Commands.CreateUser;

public record CreateUserCommand(
    // TODO PARA TI: reemplaza Name por FirstName y LastName para no guardar el mismo texto dos veces.
    string Name,
    string Email,
    string Password) : IRequest<Guid>; // O el tipo de retorno que ya tengas definido (ej. Unit, int, etc.)
