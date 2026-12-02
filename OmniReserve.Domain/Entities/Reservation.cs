using OmniReserve.Domain.Enums;
using OmniReserve.Domain.Exceptions;

namespace OmniReserve.Domain.Entities;

public class Reservation
{
    // TODO PARA TI: elimina estos campos object; no inicializan las propiedades persistidas de la entidad.
    private object roomId;
    private object userId;
    private object startDate;
    private object endDate;

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid RoomId { get; private set; }
    public DateTime CheckInDate { get; private set; }
    public DateTime CheckOutDate { get; private set; }
    public decimal TotalPrice { get; private set; }
    public ReservationStatus Status { get; private set; }

    public Room Room { get; private set; } = null!;
    public User User { get; private set; } = null!;
    // TODO PARA TI: quita StartDate/EndDate o conviértelos en alias ignorados por EF; conserva un solo par de fechas.
    public DateTime EndDate { get; set; }
    public DateTime StartDate { get; set; }

    public Reservation(Guid userId, Guid roomId, DateTime checkInDate, DateTime checkOutDate, decimal totalPrice)
    {
        if (checkInDate >= checkOutDate)
            throw new InvalidReservationDatesException();

        Id = Guid.NewGuid();
        UserId = userId;
        RoomId = roomId;
        CheckInDate = checkInDate;
        CheckOutDate = checkOutDate;
        TotalPrice = totalPrice;
        Status = ReservationStatus.Pending;
    }

    // TODO PARA TI: elimina este constructor object; usa el constructor tipado de arriba y pásale también TotalPrice.
    public Reservation(object roomId, object userId, object startDate, object endDate)
    {
        this.roomId = roomId;
        this.userId = userId;
        this.startDate = startDate;
        this.endDate = endDate;
    }
}
