using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using Xunit;
using System.Text;
using System.Text.Json;

namespace OmniReserve.IntegrationTests;

public class RoomsControllerTests
{
    [Fact]
    public async Task CreateRoom_ReturnsCreatedResponse()
    {
        {
            // 1. Arrange
            var factory = new OmniReserveWebApplicationFactory();
            var client = factory.CreateClient();

            // Construir el Request DTO coincidiendo con CreateRoomCommand (Día 04/05)
            var newRoom = new
            {
                RoomNumber = "999",
                Type = 2, // RoomType.Suite
                PricePerNight = 500m
            };

            var content = new StringContent(
                JsonSerializer.Serialize(newRoom),
                Encoding.UTF8,
                "application/json"
            );

            // 2. Act
            // Enviamos el POST para guardar en base de datos
            var response = await client.PostAsync("/api/rooms", content);

            // 3. Assert
            // Validamos que el servidor haya respondido con un 201 Created
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            // (Opcional) Validar que el header Location exista para HATEOAS
            Assert.NotNull(response.Headers.Location);
        }
    }
    [Fact]
    public async Task GetRooms_ReturnsOk()
    {

        // Arrange (Usando la nueva clase)
        var factory = new OmniReserveWebApplicationFactory();
        var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/rooms");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
    [Fact]
    public async Task GetRoomById_WhenRoomDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        // TODO PARA TI: usa OmniReserveWebApplicationFactory para emplear la base InMemory.
        var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();
        var fakeId = Guid.NewGuid(); // Un ID que es imposible que exista

        // Act
        var response = await client.GetAsync($"/api/rooms/{fakeId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateRoom_WithInvalidJson_ReturnsBadRequest()
    {
        // Arrange
        // TODO PARA TI: usa OmniReserveWebApplicationFactory también en esta prueba.
        var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();

        // Enviamos un JSON inválido (RoomNumber vacío y PricePerNight negativo)
        var badRequestPayload = new { RoomNumber = "", Type = 0, PricePerNight = -10 };
        var content = new StringContent(
            JsonSerializer.Serialize(badRequestPayload),
            Encoding.UTF8,
            "application/json");

        // Act
        // (O usar "/api/users" / "/api/users/login" dado que "/api/reservations" requiere Token JWT)
        var response = await client.PostAsync("/api/rooms", content);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
