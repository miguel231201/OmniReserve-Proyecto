using MediatR;
using OmniReserve.Application.Common.Exceptions;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Domain.Entities;
using OmniReserve.Domain.Exceptions;

namespace OmniReserve.Application.Reservations.Commands.CreateReservation;

public record CreateReservationCommand(
    Guid UserId,
    Guid RoomId,
    DateTime StartDate,
    DateTime EndDate) : IRequest<Guid>;

public class CreateReservationCommandHandler
    : IRequestHandler<CreateReservationCommand, Guid>
{
    private readonly IReservationRepository _reservationRepository;
    private readonly IRoomRepository _roomRepository;

    public CreateReservationCommandHandler(
        IReservationRepository reservationRepository,
        IRoomRepository roomRepository)
    {
        _reservationRepository = reservationRepository;
        _roomRepository = roomRepository;
    }

    public async Task<Guid> Handle(
        CreateReservationCommand request,
        CancellationToken cancellationToken)
    {
        if (request.StartDate.Date >= request.EndDate.Date)
            throw new InvalidReservationDatesException();

        var room = await _roomRepository.GetByIdAsync(request.RoomId);

        if (room is null)
            throw new NotFoundException(
                $"No existe la habitación con identificador {request.RoomId}.");

        var isAvailable = await _reservationRepository.IsRoomAvailableAsync(
            request.RoomId,
            request.StartDate,
            request.EndDate);

        if (!room.IsAvailable || !isAvailable)
            throw new RoomNotAvailableException(room.RoomNumber);

        var nights = (request.EndDate.Date - request.StartDate.Date).Days;
        var totalPrice = room.PricePerNight * nights;

        var reservation = new Reservation(
            request.UserId,
            request.RoomId,
            request.StartDate,
            request.EndDate,
            totalPrice);

        await _reservationRepository.AddAsync(reservation);

        return reservation.Id;
    }
}