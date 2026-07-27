using System;
using ClienteApi.Domain.Common;
using ClienteApi.Domain.Entities;
using ClienteApi.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace ClienteApi.Test.Domain.Entities;

public class ClientTests
{
    private const string ValidCnpj = "12345678000195";
    private const string InvalidCnpj = "12345678000199";

    [Fact]
    public void CreateClient_WithValidData_ShouldInitializeCorrectly()
    {
        // Arrange
        var nomeFantasia = "Empresa Teste LTDA";

        // Act
        var client = new Client(nomeFantasia, ValidCnpj);

        // Assert
        client.Id.Should().NotBeEmpty();
        client.NomeFantasia.Should().Be(nomeFantasia);
        client.CNPJ.Should().NotBeNull();
        client.CNPJ.Numero.Should().Be(ValidCnpj);
        client.IsActive.Should().BeTrue();
    }

    [Fact]
    public void CreateClient_WithCnpjValueObject_ShouldInitializeCorrectly()
    {
        // Arrange
        var nomeFantasia = "Empresa Teste LTDA";
        var cnpjVo = new Cnpj(ValidCnpj);

        // Act
        var client = new Client(nomeFantasia, cnpjVo);

        // Assert
        client.CNPJ.Should().Be(cnpjVo);
        client.CNPJ.Numero.Should().Be(ValidCnpj);
    }

    [Fact]
    public void CreateClient_WithInvalidCnpj_ShouldThrowDomainException()
    {
        // Act
        Action action = () => new Client("Empresa Teste", InvalidCnpj);

        // Assert
        action.Should().Throw<DomainException>()
            .WithMessage("*inválido*");
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void CreateClient_WithEmptyNomeFantasia_ShouldThrowDomainException(string? invalidNome)
    {
        // Act
        Action action = () => new Client(invalidNome!, ValidCnpj);

        // Assert
        action.Should().Throw<DomainException>()
            .WithMessage("*Nome Fantasia*");
    }

    [Fact]
    public void CreateClient_WithNomeFantasiaTooShort_ShouldThrowDomainException()
    {
        // Act
        Action action = () => new Client("A", ValidCnpj);

        // Assert
        action.Should().Throw<DomainException>()
            .WithMessage("*entre 2 e 200 caracteres*");
    }

    [Fact]
    public void UpdateNomeFantasia_WithValidData_ShouldUpdateCorrectly()
    {
        // Arrange
        var client = new Client("Nome Antigo", ValidCnpj);
        var novoNome = "Novo Nome LTDA";

        // Act
        client.UpdateNomeFantasia(novoNome);

        // Assert
        client.NomeFantasia.Should().Be(novoNome);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void UpdateNomeFantasia_WithInvalidData_ShouldThrowDomainException(string? invalidNome)
    {
        // Arrange
        var client = new Client("Nome Antigo", ValidCnpj);

        // Act
        Action action = () => client.UpdateNomeFantasia(invalidNome!);

        // Assert
        action.Should().Throw<DomainException>()
            .WithMessage("*Nome Fantasia*");
    }

    [Fact]
    public void Deactivate_ShouldSetIsActiveToFalse()
    {
        // Arrange
        var client = new Client("Empresa Teste", ValidCnpj);

        // Act
        client.Deactivate();

        // Assert
        client.IsActive.Should().BeFalse();
    }
}
