using FluentAssertions;
using ERP.Application.Features.Finance.Accounts.Commands;
using ERP.Domain.Entities.Finance;
using ERP.Domain.Interfaces;
using MediatR;
using Moq;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class AccountServiceTests
{
    private readonly Mock<IAccountRepository> _repositoryMock;

    public AccountServiceTests()
    {
        _repositoryMock = new Mock<IAccountRepository>();
    }

    [Fact]
    public async Task CreateAccount_ShouldReturnNewAccount()
    {
        var command = new CreateAccountCommand(
            "1001", "Cash", "Asset", null, "Cash on hand", "USD", true);

        _repositoryMock.Setup(x => x.AddAsync(It.IsAny<Account>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Account { Id = Guid.NewGuid() });

        var handler = new CreateAccountHandler(_repositoryMock.Object);
        var result = await handler.Handle(command, CancellationToken.None);

        result.Should().NotBeEmpty();
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<Account>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAccount_ShouldUpdateFields()
    {
        var accountId = Guid.NewGuid();
        var account = new Account
        {
            Id = accountId,
            Code = "1001",
            Name = "Cash",
            AccountType = "Asset",
            IsActive = true
        };

        _repositoryMock.Setup(x => x.GetByIdAsync(accountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);

        var command = new UpdateAccountCommand(accountId, "Cash and Equivalents", "Updated description", null, true);
        var handler = new UpdateAccountHandler(_repositoryMock.Object);
        var result = await handler.Handle(command, CancellationToken.None);

        account.Name.Should().Be("Cash and Equivalents");
        account.Description.Should().Be("Updated description");
    }

    [Fact]
    public async Task DeleteAccount_ShouldThrow_WhenNotFound()
    {
        var accountId = Guid.NewGuid();
        _repositoryMock.Setup(x => x.GetByIdAsync(accountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Account?)null);

        var handler = new DeleteAccountHandler(_repositoryMock.Object);
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => handler.Handle(new DeleteAccountCommand(accountId), CancellationToken.None));
    }

    [Fact]
    public async Task CreateAccount_WithInvalidCode_ShouldThrowValidationException()
    {
        var command = new CreateAccountCommand(
            "", "Cash", "Asset", null, null, "USD", true);

        var validator = new CreateAccountCommandValidator();
        var result = await validator.ValidateAsync(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Code");
    }

    [Fact]
    public async Task CreateAccount_WithInvalidType_ShouldThrowValidationException()
    {
        var command = new CreateAccountCommand(
            "1001", "Cash", "Invalid", null, null, "USD", true);

        var validator = new CreateAccountCommandValidator();
        var result = await validator.ValidateAsync(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "AccountType");
    }
}
