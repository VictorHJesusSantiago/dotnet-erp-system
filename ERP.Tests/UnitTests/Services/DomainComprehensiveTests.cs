using FluentAssertions;
using ERP.Domain.Common;
using ERP.Domain.Entities.Finance;
using ERP.Domain.Entities.Inventory;
using ERP.Domain.Entities.Sales;
using ERP.Domain.Entities.HR;
using ERP.Domain.Entities.SupplyChain;
using ERP.Domain.Entities.ProjectManagement;
using ERP.Domain.Entities.CRM;
using ERP.Domain.Entities.UserManagement;
using Xunit;

namespace ERP.Tests.UnitTests.Services;

public class BaseEntityComprehensiveTests
{
    private class TestEntity : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }

    [Fact]
    public void Should_Set_Default_Id()
    {
        var entity = new TestEntity();
        entity.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Should_Set_CreatedAt()
    {
        var before = DateTime.UtcNow;
        var entity = new TestEntity();
        var after = DateTime.UtcNow;
        entity.CreatedAt.Should().BeOnOrAfter(before).And.BeOnOrAfter(after);
    }

    [Fact]
    public void Should_Set_IsActive_True()
    {
        var entity = new TestEntity();
        entity.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Should_Set_IsDeleted_False()
    {
        var entity = new TestEntity();
        entity.IsDeleted.Should().BeFalse();
    }

    [Fact]
    public void Should_Set_CreatedBy()
    {
        var entity = new TestEntity { CreatedBy = "admin" };
        entity.CreatedBy.Should().Be("admin");
    }

    [Fact]
    public void Should_Set_LastModifiedAt()
    {
        var entity = new TestEntity();
        entity.LastModifiedAt.Should().BeNull();
    }

    [Fact]
    public void Should_Set_ConcurrencyToken()
    {
        var entity = new TestEntity();
        entity.ConcurrencyToken.Should().NotBeNull();
    }

    [Fact]
    public void Should_Set_DomainEvents()
    {
        var entity = new TestEntity();
        entity.DomainEvents.Should().BeEmpty();
    }

    [Fact]
    public void Should_Clear_DomainEvents()
    {
        var entity = new TestEntity();
        entity.ClearDomainEvents();
        entity.DomainEvents.Should().BeEmpty();
    }
}

public class ResultComprehensiveTests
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
        var result = Result<string>.Failure("Error");
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Error");
    }

    [Fact]
    public void Should_Create_Success_Result_Without_Value()
    {
        var result = Result.Success();
        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public void Should_Create_Success_Result_With_Null_Value()
    {
        var result = Result<string>.Success(null);
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeNull();
    }
}

public class DomainExceptionComprehensiveTests
{
    [Fact]
    public void Should_Create_Exception_With_Message()
    {
        var ex = new DomainException("Test error");
        ex.Message.Should().Be("Test error");
    }

    [Fact]
    public void Should_Create_Exception_With_Code()
    {
        var ex = new DomainException("NOT_FOUND", "Entity not found");
        ex.Code.Should().Be("NOT_FOUND");
        ex.Message.Should().Be("Entity not found");
    }

    [Fact]
    public void Should_Be_Inner_Exception()
    {
        var inner = new InvalidOperationException("Inner");
        var ex = new DomainException("Outer", inner);
        ex.InnerException.Should().Be(inner);
    }
}

public class EnumerationComprehensiveTests
{
    private class TestEnumeration : Enumeration
    {
        public static TestEnumeration First = new(1, "First");
        public static TestEnumeration Second = new(2, "Second");
        public static TestEnumeration Third = new(3, "Third");

        public TestEnumeration(int id, string name) : base(id, name) { }

        public static IEnumerable<TestEnumeration> GetAll() => new[] { First, Second, Third };
    }

    [Fact]
    public void Should_Get_All()
    {
        var all = TestEnumeration.GetAll();
        all.Should().HaveCount(3);
    }

    [Fact]
    public void Should_Find_By_Id()
    {
        var result = TestEnumeration.FromValue<TestEnumeration>(2);
        result.Should().Be(TestEnumeration.Second);
    }

    [Fact]
    public void Should_Find_By_Name()
    {
        var result = TestEnumeration.FromDisplayName<TestEnumeration>("Third");
        result.Should().Be(TestEnumeration.Third);
    }

    [Fact]
    public void Should_Throw_When_Not_Found()
    {
        Action act = () => TestEnumeration.FromValue<TestEnumeration>(99);
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Should_Have_Correct_Id()
    {
        TestEnumeration.First.Id.Should().Be(1);
        TestEnumeration.Second.Id.Should().Be(2);
        TestEnumeration.Third.Id.Should().Be(3);
    }

    [Fact]
    public void Should_Have_Correct_Name()
    {
        TestEnumeration.First.Name.Should().Be("First");
        TestEnumeration.Second.Name.Should().Be("Second");
        TestEnumeration.Third.Name.Should().Be("Third");
    }
}
