using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Domain.Entities;

namespace OmniReserve.Application.Rooms.Queries.GetAllRooms;

public class GetAllRoomsQueryHandler : IRequestHandler<GetAllRoomsQuery, List<Room>>
{
    private readonly IRoomRepository _roomRepository;
    private readonly IDistributedCache _cache;
    private const string CACHE_KEY = "rooms_catalog";

    public GetAllRoomsQueryHandler(IRoomRepository roomRepository, IDistributedCache cache)
    {
        _roomRepository = roomRepository;
        _cache = cache;
    }

    public async Task<List<Room>> Handle(GetAllRoomsQuery request, CancellationToken cancellationToken)
    {
        // 1. CHEQUEAR LA CACHÉ
        var cachedData = await _cache.GetStringAsync(CACHE_KEY, cancellationToken);

        if (!string.IsNullOrEmpty(cachedData))
        {
            // CACHE HIT: Retornar los datos deserializados
            return JsonSerializer.Deserialize<List<Room>>(cachedData)!;
        }

        // 2. CACHE MISS: Ir a la fuente de la verdad (DB)
        var rooms = await _roomRepository.GetAllAsync(cancellationToken);

        // 3. ACTUALIZAR CACHÉ (Evitar datos obsoletos con un TTL)
        var cacheOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5) // TTL de 5 min
        };

        var serializedRooms = JsonSerializer.Serialize(rooms);
        await _cache.SetStringAsync(CACHE_KEY, serializedRooms, cacheOptions, cancellationToken);

        // 4. Retornar los datos recién extraídos
        return rooms;
    }
}