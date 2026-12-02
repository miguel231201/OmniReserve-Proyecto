using System.Text.Json;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Application.Rooms.Queries.GetRoomById;

namespace OmniReserve.Application.Rooms.Queries.GetAllRooms;

public class GetAllRoomsQueryHandler : IRequestHandler<GetAllRoomsQuery, List<RoomResponseDto>>
{
    private readonly IRoomRepository _roomRepository;
    private readonly IDistributedCache _cache;
    private const string CACHE_KEY = "rooms_catalog";

    public GetAllRoomsQueryHandler(IRoomRepository roomRepository, IDistributedCache cache)
    {
        _roomRepository = roomRepository;
        _cache = cache;
    }

    public async Task<List<RoomResponseDto>> Handle(GetAllRoomsQuery request, CancellationToken cancellationToken)
    {
        // 1. CHEQUEAR LA CACHÉ
        var cachedData = await _cache.GetStringAsync(CACHE_KEY, cancellationToken);

        if (!string.IsNullOrEmpty(cachedData))
        {
            var fromCache = JsonSerializer.Deserialize<List<RoomResponseDto>>(cachedData);
            if (fromCache is not null) return fromCache;
        }

        // 2. CACHE MISS: ir a la base de datos y mapear a DTO
        var rooms = await _roomRepository.GetAllAsync(cancellationToken);
        var dtos = rooms
            .Select(r => new RoomResponseDto(r.Id, r.RoomNumber, r.Type.ToString(), r.PricePerNight, r.IsAvailable))
            .ToList();

        // 3. ACTUALIZAR CACHÉ con TTL de 5 minutos
        var cacheOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
        };
        await _cache.SetStringAsync(CACHE_KEY, JsonSerializer.Serialize(dtos), cacheOptions, cancellationToken);

        // 4. Retornar
        return dtos;
    }
}