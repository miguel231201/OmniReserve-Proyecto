using MediatR;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Domain.Entities;
using OmniReserve.Domain.ValueObjects;

namespace OmniReserve.Application.Users.Commands.CreateUser;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Guid>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public CreateUserCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var email = new EmailAddress(request.Email);
        string secureHash = _passwordHasher.Hash(request.Password);
        // TODO PARA TI: tras cambiar CreateUserCommand, pasa FirstName y LastName por separado a User.
        var user = new User(request.Name, request.Name, email, secureHash);
        await _userRepository.AddAsync(user);
        return user.Id;
    }
}
