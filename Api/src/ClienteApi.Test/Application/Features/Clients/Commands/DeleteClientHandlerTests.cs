using System;
using System.Threading;
using System.Threading.Tasks;
using ClienteApi.Application.Features.Clients.Commands.DeleteClient;
using ClienteApi.Domain.Common.Exceptions;
using ClienteApi.Domain.Entities;
using ClienteApi.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace ClienteApi.Test.Application.Features.Clients.Commands;

public class DeleteClientHandlerTests
{
    private readonly Mock<IClientRepository> _repositoryMock;
    private readonly DeleteClientHandler _handler;
    private const string ValidCnpj = "12345678000195";

    public DeleteClientHandlerTests()
    {
        _repositoryMock = new Mock<IClientRepository>();
        _handler = new DeleteClientHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WithExistingActiveClient_ShouldDeactivateClientAndUpdateRepository()
    {
        // Arrange
        var client = new Client("Empresa Ativa", ValidCnpj);
        var command = new DeleteClientCommand(client.Id);

        _repositoryMock
            .Setup(r => r.GetByIdAsync(client.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(client);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        client.IsActive.Should().BeFalse();
        _repositoryMock.Verify(r => r.UpdateAsync(client, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithNonExistentClient_ShouldThrowNotFoundException()
    {
        // Arrange
        var clientId = Guid.NewGuid();
        var command = new DeleteClientCommand(clientId);

        _repositoryMock
            .Setup(r => r.GetByIdAsync(clientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Client?)null);

        // Act
        Func<Task> action = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await action.Should().ThrowAsync<NotFoundException>();
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Client>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
