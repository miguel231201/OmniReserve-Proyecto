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
}
