using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using OmniReserve.Application.Users.Commands.LoginUser;
using MediatR;

namespace OmniReserve.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly ISender _sender;

    public UsersController(ISender sender)
    {
        _sender = sender;
    }
    // ... dependencias (ISender / IMediator) y endpoint Register
    [HttpPost("login")]
    [EnableRateLimiting("AuthLimit")] // El escudo táctico
    public async Task<IActionResult> Login([FromBody] LoginUserCommand command)
    {
        var token = await _sender.Send(command);
        return Ok(new { Token = token });
    }

    // TODO PARA TI: agrega aquí POST /register que reciba CreateUserCommand,
    // lo envíe con _sender.Send(...) y responda 201 Created.
}
