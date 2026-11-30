using MediatR;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Domain.ValueObjects;

namespace OmniReserve.Application.Users.Commands.LoginUser;

public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, string>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtProvider _jwtProvider;

    public LoginUserCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtProvider jwtProvider)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtProvider = jwtProvider;
    }

    public async Task<string> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        // 1. Convertir y validar primitivos
        var emailAddress = new EmailAddress(request.Email);

        // 2. Extraer Entidad
        var user = await _userRepository.GetByEmailAsync(emailAddress);

        // 3. Fallo genérico de usuario inexistente
        if (user is null)
        {
            throw new Exception("Credenciales inválidas.");
        }

        // 4. Verificación Criptográfica
        bool isValidPassword = _passwordHasher.Verify(request.Password, user.PasswordHash);

        // 5. Fallo genérico de contraseña incorrecta
        if (!isValidPassword)
        {
            throw new Exception("Credenciales inválidas.");
        }

        // 6. Generación del Token (Éxito)
        string token = _jwtProvider.Generate(user);

        return token;
    }
}