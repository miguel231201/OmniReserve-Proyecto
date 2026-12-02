using NSubstitute;
using Xunit;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Application.Reservations.Commands.CreateReservation;
using OmniReserve.Domain.Entities;
using System;
using OmniReserve.Domain.Enums;

namespace OmniReserve.UnitTests;

public class CreateReservationCommandHandlerTests
{
    [Fact]
    public async Task Handle_WhenRoomIsNotAvailable_ThrowsException()
    {
        // 1. Arrange
        var reservationRepoMock = Substitute.For<IReservationRepository>();

        var command = new CreateReservationCommand(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(3));

        // STUB CRÍTICO: Forzamos el fallo simulando que la habitación ya está ocupada en esas fechas
        reservationRepoMock
            .IsRoomAvailableAsync(command.RoomId, command.StartDate, command.EndDate)
            .Returns(false);

        var roomRepositoryMock = Substitute.For<IRoomRepository>();
        roomRepositoryMock
            .GetByIdAsync(command.RoomId)
            .Returns(new Room("101", RoomType.Single, 100m));

        var handler = new CreateReservationCommandHandler(
            reservationRepoMock,
            roomRepositoryMock);

        // 2. Act & Assert
        // Capturamos el acto de invocar el handler en una función Func<Task>
        Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

        // Afirmamos que ejecutar la función arroja la excepción esperada (Exception o RoomNotAvailableException)
        await Assert.ThrowsAsync<Exception>(act);

        // 3. Aserción Negativa (Lo que NO debió pasar)
        // Afirmamos solemnemente que NUNCA se llamó al método de guardado
        await reservationRepoMock.DidNotReceive().AddAsync(Arg.Any<Reservation>());
    }
    [Fact]
    public async Task Handle_WhenValidCommand_ReturnsNewReservationIdAndSaves()
    {
        // 1. Arrange
        // Crear Mock de la dependencia del Handler (Día 15)
        var reservationRepoMock = Substitute.For<IReservationRepository>();

        // Preparar comando válido
        var command = new CreateReservationCommand(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(3));

        // Programar el comportamiento del Stub: Fingir que la habitación SÍ está disponible
        reservationRepoMock
            .IsRoomAvailableAsync(command.RoomId, command.StartDate, command.EndDate)
            .Returns(true);

        // Instanciar el Handler pasando el Mock (si el alumno también inyectó IRoomRepository, pasar su mock con new Room("101", RoomType.Single, 100m))
        var roomRepositoryMock = Substitute.For<IRoomRepository>();
        roomRepositoryMock
            .GetByIdAsync(command.RoomId)
            .Returns(new Room("101", RoomType.Single, 100m));

        var handler = new CreateReservationCommandHandler(
            reservationRepoMock,
            roomRepositoryMock);

        // 2. Act
        // Llamar a Handle manualmente
        var resultId = await handler.Handle(command, CancellationToken.None);

        // 3. Assert
        // A. Validar que devolvió un ID válido
        Assert.NotEqual(Guid.Empty, resultId);

        // B. Validar comportamiento (Spy): Se debió haber insertado la reserva exactamente 1 vez
        await reservationRepoMock.Received(1).AddAsync(Arg.Any<Reservation>());

    }
}