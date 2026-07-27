using System;
using System.Threading;
using System.Threading.Tasks;
using ClienteApi.Application.Features.Clients.Commands.CreateClient;
using ClienteApi.Domain.Common.Exceptions;
using ClienteApi.Domain.Entities;
using ClienteApi.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace ClienteApi.Test.Application.Features.Clients.Commands;

public class CreateClientHandlerTests
{
    private readonly Mock<IClientRepository> _repositoryMock;
    private readonly CreateClientHandler _handler;
    private const string ValidCnpj = "12345678000195";

    public CreateClientHandlerTests()
    {
        _repositoryMock = new Mock<IClientRepository>();
        _handler = new CreateClientHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ShouldCreateClientAndReturnId()
    {
        // Arrange
        var command = new CreateClientCommand
        {
            NomeFantasia = "Empresa ABC LTDA",
            CNPJ = ValidCnpj
        };

        _repositoryMock
            .Setup(r => r.ExistsByCnpjAsync(command.CNPJ, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeEmpty();
        _repositoryMock.Verify(r => r.AddAsync(It.Is<Client>(c => 
            c.NomeFantasia == command.NomeFantasia && 
            c.CNPJ.Numero == command.CNPJ), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithDuplicateCnpj_ShouldThrowConflictException()
    {
        // Arrange
        var command = new CreateClientCommand
        {
            NomeFantasia = "Empresa ABC LTDA",
            CNPJ = ValidCnpj
        };

        _repositoryMock
            .Setup(r => r.ExistsByCnpjAsync(command.CNPJ, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        Func<Task> action = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await action.Should().ThrowAsync<ConflictException>()
            .WithMessage($"*{command.CNPJ}*");

        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Client>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
