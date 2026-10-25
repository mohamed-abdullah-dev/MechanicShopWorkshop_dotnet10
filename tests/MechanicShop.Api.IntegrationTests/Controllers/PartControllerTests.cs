using System.Net;
using System.Net.Http.Json;
using MechanicShop.Api.IntegrationTests.Common;
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Application.Features.Parts.Dtos;
using MechanicShop.Contracts.Requests.Parts;
using MechanicShop.Tests.Common.Security;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace MechanicShop.Api.IntegrationTests.Controllers;

[Collection(WebAppFactoryCollection.CollectionName)]
public class PartControllerTests(WebAppFactory webAppFactory)
{
    private readonly AppHttpClient _client = webAppFactory.CreateAppHttpClient();
    private readonly IAppDbContext _context = webAppFactory.CreateAppDbContext();

    [Fact]
    public async Task GetParts_ShouldReturnOk_WithPartsList()
    {
        // Arrange
        var token = await _client.GenerateTokenAsync(TestUsers.Manager);
        _client.SetAuthorizationHeader(token);

        // Act
        var response = await _client.GetAsync(
            "/api/v1.0/parts",
            TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var parts = await response.Content.ReadFromJsonAsync<List<PartDto>>(
            TestContext.Current.CancellationToken);
        Assert.NotNull(parts);
        Assert.NotEmpty(parts);
    }

    [Fact]
    public async Task GetPartById_WhenPartExists_ShouldReturnOk()
    {
        // Arrange
        var token = await _client.GenerateTokenAsync(TestUsers.Manager);
        _client.SetAuthorizationHeader(token);

        var existingPart = await _context.Parts.FirstAsync(TestContext.Current.CancellationToken);

        // Act
        var response = await _client.GetAsync(
            $"/api/v1.0/parts/{existingPart.Id}",
            TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var partDto = await response.Content.ReadFromJsonAsync<PartDto>(
            TestContext.Current.CancellationToken);
        Assert.NotNull(partDto);
        Assert.Equal(existingPart.Id, partDto.PartId);
        Assert.Equal(existingPart.Name, partDto.Name);
    }

    [Fact]
    public async Task GetPartById_WhenPartDoesNotExist_ShouldReturnNotFound()
    {
        // Arrange
        var token = await _client.GenerateTokenAsync(TestUsers.Manager);
        _client.SetAuthorizationHeader(token);
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync(
            $"/api/v1.0/parts/{nonExistentId}",
            TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreatePart_WhenValidRequestAsManager_ShouldReturnCreated()
    {
        // Arrange
        var token = await _client.GenerateTokenAsync(TestUsers.Manager);
        _client.SetAuthorizationHeader(token);

        var uniqueName = "Test Filter " + Guid.NewGuid().ToString("N")[..6];
        var request = new CreatePartRequest(
            Name: uniqueName,
            Cost: 65m,
            StockQuantity: 25,
            ReorderThreshold: 5);

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/v1.0/parts",
            request,
            TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var createdPart = await response.Content.ReadFromJsonAsync<PartDto>(
            TestContext.Current.CancellationToken);
        Assert.NotNull(createdPart);
        Assert.Equal(uniqueName, createdPart.Name);
        Assert.Equal(65m, createdPart.Cost);
        Assert.Equal(25, createdPart.StockQuantity);
    }

    [Fact]
    public async Task CreatePart_WhenUserIsLabor_ShouldReturnForbidden()
    {
        // Arrange
        var token = await _client.GenerateTokenAsync(TestUsers.Labor01);
        _client.SetAuthorizationHeader(token);

        var request = new CreatePartRequest(
            Name: "Unauthorized Part " + Guid.NewGuid().ToString("N")[..6],
            Cost: 50m,
            StockQuantity: 10,
            ReorderThreshold: 2);

        // Act
        var response = await _client.PostAsJsonAsync(
            "/api/v1.0/parts",
            request,
            TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task UpdatePart_WhenValidRequestAsManager_ShouldReturnNoContent()
    {
        // Arrange
        var token = await _client.GenerateTokenAsync(TestUsers.Manager);
        _client.SetAuthorizationHeader(token);

        var createRequest = new CreatePartRequest(
            Name: "Part To Update " + Guid.NewGuid().ToString("N")[..6],
            Cost: 40m,
            StockQuantity: 15,
            ReorderThreshold: 3);

        var createResponse = await _client.PostAsJsonAsync(
            "/api/v1.0/parts",
            createRequest,
            TestContext.Current.CancellationToken);
        var created = await createResponse.Content.ReadFromJsonAsync<PartDto>(
            TestContext.Current.CancellationToken);
        Assert.NotNull(created);

        var updateRequest = new UpdatePartRequest(
            Name: "Updated Name " + Guid.NewGuid().ToString("N")[..6],
            Cost: 75m,
            ReorderThreshold: 8);

        // Act
        var response = await _client.PutAsJsonAsync(
            $"/api/v1.0/parts/{created.PartId}",
            updateRequest,
            TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task RestockPart_WhenValidRequestAsManager_ShouldReturnNoContent()
    {
        // Arrange
        var token = await _client.GenerateTokenAsync(TestUsers.Manager);
        _client.SetAuthorizationHeader(token);

        var createRequest = new CreatePartRequest(
            Name: "Part To Restock " + Guid.NewGuid().ToString("N")[..6],
            Cost: 30m,
            StockQuantity: 10,
            ReorderThreshold: 4);

        var createResponse = await _client.PostAsJsonAsync(
            "/api/v1.0/parts",
            createRequest,
            TestContext.Current.CancellationToken);
        var created = await createResponse.Content.ReadFromJsonAsync<PartDto>(
            TestContext.Current.CancellationToken);
        Assert.NotNull(created);

        var restockRequest = new RestockPartRequest(Quantity: 20);

        // Act
        var response = await _client.PutAsJsonAsync(
            $"/api/v1.0/parts/{created.PartId}/restock",
            restockRequest,
            TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task DeletePart_WhenPartNotInUse_ShouldReturnNoContent()
    {
        // Arrange
        var token = await _client.GenerateTokenAsync(TestUsers.Manager);
        _client.SetAuthorizationHeader(token);

        var createRequest = new CreatePartRequest(
            Name: "Part To Delete " + Guid.NewGuid().ToString("N")[..6],
            Cost: 20m,
            StockQuantity: 5,
            ReorderThreshold: 1);

        var createResponse = await _client.PostAsJsonAsync(
            "/api/v1.0/parts",
            createRequest,
            TestContext.Current.CancellationToken);
        var created = await createResponse.Content.ReadFromJsonAsync<PartDto>(
            TestContext.Current.CancellationToken);
        Assert.NotNull(created);

        // Act
        var response = await _client.DeleteAsync(
            $"/api/v1.0/parts/{created.PartId}",
            TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
}
