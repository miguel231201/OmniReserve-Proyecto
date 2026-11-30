using MediatR;
using OmniReserve.Domain.Entities;

namespace OmniReserve.Application.Reservations.Queries.GetAllReservations;

// Nota: En un sistema real usaríamos un DTO en vez de la entidad, pero esto basta para la lógica RBAC.
public record GetAllReservationsQuery() : IRequest<List<Reservation>>;