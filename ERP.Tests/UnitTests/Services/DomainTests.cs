using FluentAssertions;
using ERP.Domain.Common;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class BaseEntityTests
{
    private class TestEntity : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
    }

    [Fact]
    public void Should_Set_Default_Values()
    {
        var entity = new TestEntity();
        entity.Id.Should().NotBeEmpty();
        entity.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        entity.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Should_Set_Created_At()
    {
        var before = DateTime.UtcNow;
        var entity = new TestEntity();
        var after = DateTime.UtcNow;
        entity.CreatedAt.Should().BeOnOrAfter(before).And.BeOnOrAfter(after);
    }

    [Fact]
    public void Should_Set_Modified_At()
    {
        var entity = new TestEntity();
        entity.LastModifiedAt.Should().BeNull();
        entity.LastModifiedBy.Should().BeNull();
    }
}

public class ResultTests
{
    [Fact]
    public void Should_Create_Success_Result()
    {
        var result = Result<string>.Success("data");
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("data");
    }

    [Fact]
    public void Should_Create_Failure_Result()
    {
        var result = Result<string>.Failure("Error occurred");
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Error occurred");
    }

    [Fact]
    public void Should_Create_Success_Result_Without_Value()
    {
        var result = Result.Success();
        result.IsSuccess.Should().BeTrue();
    }
}

public class DomainExceptionTests
{
    [Fact]
    public void Should_Create_Domain_Exception()
    {
        var ex = new DomainException("Test error");
        ex.Message.Should().Be("Test error");
    }

    [Fact]
    public void Should_Create_Domain_Exception_With_Code()
    {
        var ex = new DomainException("NOT_FOUND", "Entity not found");
        ex.Code.Should().Be("NOT_FOUND");
        ex.Message.Should().Be("Entity not found");
    }
}

public class EnumerationTests
{
    private class TestEnumeration : Enumeration
    {
        public static TestEnumeration First = new(1, "First");
        public static TestEnumeration Second = new(2, "Second");

        public TestEnumeration(int id, string name) : base(id, name) { }

        public static IEnumerable<TestEnumeration> GetAll() => new[] { First, Second };
    }

    [Fact]
    public void Should_Get_All_Enumerations()
    {
        var all = TestEnumeration.GetAll();
        all.Should().HaveCount(2);
    }

    [Fact]
    public void Should_Find_By_Id()
    {
        var result = TestEnumeration.FromValue<TestEnumeration>(1);
        result.Should().Be(TestEnumeration.First);
    }

    [Fact]
    public void Should_Find_By_Name()
    {
        var result = TestEnumeration.FromDisplayName<TestEnumeration>("Second");
        result.Should().Be(TestEnumeration.Second);
    }
}
