using OmniReserve.Domain.Entities;

namespace OmniReserve.Application.Common.Interfaces;

public interface IReservationRepository
{
    Task AddAsync(Reservation reservation);
    Task<Reservation?> GetReservationWithDetailsAsync(Guid id);
    Task<bool> IsRoomAvailableAsync(Guid roomId, DateTime start, DateTime end);
    Task<List<Reservation>> GetAllAsync();
}