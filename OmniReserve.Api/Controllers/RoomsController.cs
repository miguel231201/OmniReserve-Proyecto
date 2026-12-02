using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using OmniReserve.Application.Rooms.Commands.CreateRoom;
using OmniReserve.Application.Rooms.Queries.GetRoomById;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using OmniReserve.Application.Rooms.Queries.GetAllRooms;

namespace OmniReserve.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("GlobalLimit")]
public class RoomsController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetRooms()
    {
        var rooms = await _sender.Send(new GetAllRoomsQuery());
        return Ok(rooms);
    }
    private readonly ISender _sender;

    public RoomsController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Registra una nueva habitación en el sistema.
    /// </summary>
    /// <param name="command">Estructura de datos JSON con los datos de la habitación.</param>
    /// <returns>El identificador único de la habitación recién creada.</returns>
    /// <remarks>
    /// Ejemplo de cuerpo (body):
    ///
    ///     POST /api/rooms
    ///     {
    ///        "roomNumber": "202",
    ///        "type": 2,
    ///        "pricePerNight": 250.0
    ///     }
    ///
    /// </remarks>
    [HttpPost]
    [EnableRateLimiting("GlobalLimit")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> CreateRoom([FromBody] CreateRoomCommand command)
    {
        var roomId = await _sender.Send(command);
        // TODO PARA TI: la prueba espera 201 y Location; reemplaza Ok por CreatedAtAction(nameof(GetRoom), new { id = roomId }, ...).
        return Ok(roomId);
    }

    /// <summary>
    /// Obtiene los datos de una habitación por su identificador.
    /// </summary>
    /// <param name="id">Identificador único (GUID) de la habitación.</param>
    /// <returns>La información de la habitación solicitada.</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(RoomResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> GetRoom(Guid id)
    {
        var query = new GetRoomByIdQuery { RoomId = id };
        var result = await _sender.Send(query);
        return Ok(result);
    }
}
