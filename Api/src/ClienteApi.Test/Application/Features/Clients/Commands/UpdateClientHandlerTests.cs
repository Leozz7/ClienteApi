using System;
using System.Threading;
using System.Threading.Tasks;
using ClienteApi.Application.Features.Clients.Commands.UpdateClient;
using ClienteApi.Domain.Common.Exceptions;
using ClienteApi.Domain.Entities;
using ClienteApi.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace ClienteApi.Test.Application.Features.Clients.Commands;

public class UpdateClientHandlerTests
{
    private readonly Mock<IClientRepository> _repositoryMock;
    private readonly UpdateClientHandler _handler;
    private const string ValidCnpj = "12345678000195";

    public UpdateClientHandlerTests()
    {
        _repositoryMock = new Mock<IClientRepository>();
        _handler = new UpdateClientHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ShouldUpdateClientNomeFantasia()
    {
        // Arrange
        var existingClient = new Client("Nome Antigo", ValidCnpj);
        var command = new UpdateClientCommand
        {
            Id = existingClient.Id,
            NomeFantasia = "Novo Nome S.A."
        };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(existingClient.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingClient);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        existingClient.NomeFantasia.Should().Be("Novo Nome S.A.");
        _repositoryMock.Verify(r => r.UpdateAsync(existingClient, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithNonExistentClient_ShouldThrowNotFoundException()
    {
        // Arrange
        var command = new UpdateClientCommand
        {
            Id = Guid.NewGuid(),
            NomeFantasia = "Novo Nome S.A."
        };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Client?)null);

        // Act
        Func<Task> action = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await action.Should().ThrowAsync<NotFoundException>();
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Client>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WithInactiveClient_ShouldThrowNotFoundException()
    {
        // Arrange
        var inactiveClient = new Client("Empresa Inativa", ValidCnpj);
        inactiveClient.Deactivate();

        var command = new UpdateClientCommand
        {
            Id = inactiveClient.Id,
            NomeFantasia = "Novo Nome S.A."
        };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(inactiveClient.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(inactiveClient);

        // Act
        Func<Task> action = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await action.Should().ThrowAsync<NotFoundException>();
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Client>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
