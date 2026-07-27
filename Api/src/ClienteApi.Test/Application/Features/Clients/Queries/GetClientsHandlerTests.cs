using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ClienteApi.Application.Features.Clients.Queries.GetClients;
using ClienteApi.Domain.Entities;
using ClienteApi.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace ClienteApi.Test.Application.Features.Clients.Queries;

public class GetClientsHandlerTests
{
    private readonly Mock<IClientRepository> _repositoryMock;
    private readonly GetClientsHandler _handler;
    private const string ValidCnpj1 = "12345678000195";
    private const string ValidCnpj2 = "00000000000191";

    public GetClientsHandlerTests()
    {
        _repositoryMock = new Mock<IClientRepository>();
        _handler = new GetClientsHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidQuery_ShouldReturnPagedResult()
    {
        // Arrange
        var query = new GetClientsQuery
        {
            PageNumber = 1,
            PageSize = 10,
            NomeFantasia = "Empresa",
            CNPJ = null
        };

        var clientsList = new List<Client>
        {
            new Client("Empresa Alfa", ValidCnpj1),
            new Client("Empresa Beta", ValidCnpj2)
        };

        _repositoryMock
            .Setup(r => r.GetPagedAsync(1, 10, "Empresa", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync((clientsList, 2));

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(2);
        result.PageNumber.Should().Be(1);
        result.PageSize.Should().Be(10);
        result.TotalPages.Should().Be(1);
    }

    [Fact]
    public async Task Handle_WithInvalidPaginationParameters_ShouldNormalizeAndReturnPagedResult()
    {
        // Arrange
        var query = new GetClientsQuery
        {
            PageNumber = -5,
            PageSize = 500 // Should normalize to 100
        };

        var clientsList = new List<Client>
        {
            new Client("Empresa Alfa", ValidCnpj1)
        };

        _repositoryMock
            .Setup(r => r.GetPagedAsync(1, 100, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync((clientsList, 1));

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.PageNumber.Should().Be(1);
        result.PageSize.Should().Be(100);
        _repositoryMock.Verify(r => r.GetPagedAsync(1, 100, null, null, It.IsAny<CancellationToken>()), Times.Once);
    }
}
