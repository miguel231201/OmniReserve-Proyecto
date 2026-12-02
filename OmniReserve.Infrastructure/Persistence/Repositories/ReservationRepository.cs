using Microsoft.EntityFrameworkCore;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Domain.Entities;
using OmniReserve.Domain.Enums;

namespace OmniReserve.Infrastructure.Persistence.Repositories;

public class ReservationRepository : IReservationRepository
{
    private readonly ApplicationDbContext _context;

    public ReservationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Reservation?> GetReservationWithDetailsAsync(Guid id)
    {
        // El orden de los Include no altera el resultado (LEFT JOINs)
        return await _context.Reservations
            .Include(r => r.User)
            .Include(r => r.Room)
            .FirstOrDefaultAsync(r => r.Id == id);
    }
    public async Task AddAsync(Reservation reservation)
    {
        await _context.Reservations.AddAsync(reservation);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Reservation>> GetAllAsync()
    {
        return await _context.Reservations
            .AsNoTracking()
            .Include(r => r.User)
            .Include(r => r.Room)
            .ToListAsync();
    }
    // TODO PARA TI: este método devuelve habitaciones y está en el repositorio incorrecto.
    // Elimínalo y agrega aquí AddAsync(Reservation) y GetAllAsync() para IReservationRepository.
    public async Task<List<Room>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Rooms.AsNoTracking().ToListAsync(cancellationToken);
    }
    public async Task<bool> IsRoomAvailableAsync(
 Guid roomId,
 DateTime start,
 DateTime end)
    {
        var overlaps = await _context.Reservations
            .AsNoTracking()
            .AnyAsync(r =>
                r.RoomId == roomId &&
                r.Status != ReservationStatus.Cancelled &&
                r.CheckInDate < end &&
                r.CheckOutDate > start);

        return !overlaps;
    }

}
