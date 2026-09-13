using FluentAssertions;
using ERP.Application.Features.Finance.JournalEntries.Commands;
using ERP.Application.Validators.Features.Finance;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class JournalEntryValidationTests
{
    private readonly CreateJournalEntryCommandValidator _validator;

    public JournalEntryValidationTests()
    {
        _validator = new CreateJournalEntryCommandValidator();
    }

    [Fact]
    public async Task Should_Pass_Valid_JournalEntry()
    {
        var command = new CreateJournalEntryCommand(
            DateTime.UtcNow, "Test entry", null, null,
            new List<JournalEntryLineCommand>
            {
                new JournalEntryLineCommand(Guid.NewGuid(), "Cash", 1000m, 0m, null),
                new JournalEntryLineCommand(Guid.NewGuid(), "Revenue", 0m, 1000m, null)
            });

        var result = await _validator.ValidateAsync(command);
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Should_Fail_When_Debits_Dont_Equal_Credits()
    {
        var command = new CreateJournalEntryCommand(
            DateTime.UtcNow, "Test entry", null, null,
            new List<JournalEntryLineCommand>
            {
                new JournalEntryLineCommand(Guid.NewGuid(), "Cash", 1000m, 0m, null),
                new JournalEntryLineCommand(Guid.NewGuid(), "Revenue", 0m, 500m, null)
            });

        var result = await _validator.ValidateAsync(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.ErrorMessage.Contains("debits must equal"));
    }

    [Fact]
    public async Task Should_Fail_When_No_Lines()
    {
        var command = new CreateJournalEntryCommand(
            DateTime.UtcNow, "Test entry", null, null,
            new List<JournalEntryLineCommand>());

        var result = await _validator.ValidateAsync(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Lines");
    }

    [Fact]
    public async Task Should_Fail_When_Only_One_Line()
    {
        var command = new CreateJournalEntryCommand(
            DateTime.UtcNow, "Test entry", null, null,
            new List<JournalEntryLineCommand>
            {
                new JournalEntryLineCommand(Guid.NewGuid(), "Cash", 1000m, 0m, null)
            });

        var result = await _validator.ValidateAsync(command);
        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public async Task Should_Fail_When_Empty_Description()
    {
        var command = new CreateJournalEntryCommand(
            DateTime.UtcNow, "", null, null,
            new List<JournalEntryLineCommand>
            {
                new JournalEntryLineCommand(Guid.NewGuid(), "Cash", 1000m, 0m, null),
                new JournalEntryLineCommand(Guid.NewGuid(), "Revenue", 0m, 1000m, null)
            });

        var result = await _validator.ValidateAsync(command);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(x => x.PropertyName == "Description");
    }
}
