using Microsoft.EntityFrameworkCore;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Domain.Entities;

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
    public async Task<List<Room>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Rooms.AsNoTracking().ToListAsync(cancellationToken);
    }

    public Task AddAsync(Reservation reservation)
    {
        throw new NotImplementedException();
    }

    public Task<bool> IsRoomAvailableAsync(Guid roomId, DateTime start, DateTime end)
    {
        throw new NotImplementedException();
    }

    public Task<List<Reservation>> GetAllAsync()
    {
        throw new NotImplementedException();
    }
}