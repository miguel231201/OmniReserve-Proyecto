using MediatR;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Domain.Entities;
using OmniReserve.Domain.ValueObjects;

namespace OmniReserve.Application.Users.Commands.CreateUser;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Guid>
{
    // ... otros repositorios (ej. IUserRepository)
    private readonly IPasswordHasher _passwordHasher;

    // Inyectando la abstracción
    public CreateUserCommandHandler(/* ... */ IPasswordHasher passwordHasher)
    {
        // ... asignaciones
        _passwordHasher = passwordHasher;
    }

}