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

    public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // 1. Transformar Value Objects (Asumiendo que EmailAddress se implementó el Día 14)
        var email = new EmailAddress(request.Email);

        // (Opcional) Reglas de negocio de validación: ¿Email ya existe? 
        // await _userRepository.ExistsByEmailAsync(...)

        // 2. Proteger credenciales ANTES de modelar el dominio
        string secureHash = _passwordHasher.Hash(request.Password);

        // 3. Crear entidad con el Hash
        var user = new User(request.Name, email, secureHash);

        // 4. Persistir
        await _userRepository.AddAsync(user);

        return user.Id;
    }
}