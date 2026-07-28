using System;
using System.Threading;
using System.Threading.Tasks;
using ClienteApi.Application.Features.Clients.Queries.GetClientById;
using ClienteApi.Domain.Common.Exceptions;
using ClienteApi.Domain.Entities;
using ClienteApi.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace ClienteApi.Test.Application.Features.Clients.Queries;

public class GetClientByIdHandlerTests
{
    private readonly Mock<IClientRepository> _repositoryMock;
    private readonly GetClientByIdHandler _handler;
    private const string ValidCnpj = "12345678000195";

    public GetClientByIdHandlerTests()
    {
        _repositoryMock = new Mock<IClientRepository>();
        _handler = new GetClientByIdHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WithExistingActiveClient_ShouldReturnClientDto()
    {
        // Arrange
        var client = new Client("Empresa Teste", ValidCnpj);
        var query = new GetClientByIdQuery(client.Id);

        _repositoryMock
            .Setup(r => r.GetByIdAsync(client.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(client.Id);
        result.NomeFantasia.Should().Be(client.NomeFantasia);
        result.CNPJ.Should().Be(ValidCnpj);
        result.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_WithNonExistentClient_ShouldThrowNotFoundException()
    {
        // Arrange
        var clientId = Guid.NewGuid();
        var query = new GetClientByIdQuery(clientId);

        _repositoryMock
            .Setup(r => r.GetByIdAsync(clientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Client?)null);

        // Act
        Func<Task> action = async () => await _handler.Handle(query, CancellationToken.None);

        // Assert
        await action.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_WithInactiveClient_ShouldThrowNotFoundException()
    {
        // Arrange
        var client = new Client("Empresa Inativa", ValidCnpj);
        client.Deactivate();
        var query = new GetClientByIdQuery(client.Id);

        _repositoryMock
            .Setup(r => r.GetByIdAsync(client.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);

        // Act
        Func<Task> action = async () => await _handler.Handle(query, CancellationToken.None);

        // Assert
        await action.Should().ThrowAsync<NotFoundException>();
    }
}
