using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using System.Security.Claims;
using OmniReserve.Application.Reservations.Commands.CreateReservation;

namespace OmniReserve.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Bloqueo Total: Sin JWT, no hay acceso.
public class ReservationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReservationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateReservation([FromBody] CreateReservationRequest request)
    {
        // 1. EXTRACCIÓN SEGURA (Prevención de IDOR)
        var userIdClaim = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userIdClaim))
        {
            return Unauthorized("Token inválido: No contiene información de usuario.");
        }

        var userId = Guid.Parse(userIdClaim);

        // 2. Orquestar el Comando combinando la Verdad Absoluta (UserId) con los Parámetros (Request)
        var command = new CreateReservationCommand(
            RoomId: request.RoomId,
            UserId: userId, // <-- Seguro
            StartDate: request.StartDate,
            EndDate: request.EndDate);

        var reservationId = await _mediator.Send(command);

        return Ok(reservationId);
    }
}
