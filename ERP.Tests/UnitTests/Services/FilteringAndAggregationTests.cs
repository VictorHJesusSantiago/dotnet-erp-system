using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.HR;
using ERP.Application.DTOs.Finance;
using ERP.Application.DTOs.Inventory;
using ERP.Application.DTOs.Sales;
using ERP.Application.DTOs.ProjectManagement;
using ERP.Application.DTOs.CRM;
using ERP.Application.DTOs.Manufacturing;
using ERP.Application.DTOs.SupplyChain;
using ERP.Application.DTOs.DocumentManagement;
using ERP.Application.DTOs.Reporting;
using ERP.Application.DTOs.UserManagement;
using ERP.Application.DTOs.Settings;
using ERP.Application.DTOs.Email;
using ERP.Application.DTOs.Integration;
using Xunit;
using FluentAssertions;

namespace ERP.Tests.UnitTests.Services;

public class DtoFilteringTests
{
    [Fact]
    public void Filter_Employees_By_Department()
    {
        var employees = new List<EmployeeListDto>
        {
            new() { Id = Guid.NewGuid(), Department = "Engineering", FirstName = "John" },
            new() { Id = Guid.NewGuid(), Department = "HR", FirstName = "Jane" },
            new() { Id = Guid.NewGuid(), Department = "Engineering", FirstName = "Bob" },
            new() { Id = Guid.NewGuid(), Department = "Sales", FirstName = "Alice" }
        };
        var filtered = employees.Where(e => e.Department == "Engineering").ToList();
        filtered.Should().HaveCount(2);
    }

    [Fact]
    public void Filter_Accounts_By_Type()
    {
        var accounts = new List<AccountListDto>
        {
            new() { Id = Guid.NewGuid(), Type = "Asset", Name = "Cash" },
            new() { Id = Guid.NewGuid(), Type = "Liability", Name = "AP" },
            new() { Id = Guid.NewGuid(), Type = "Asset", Name = "AR" },
            new() { Id = Guid.NewGuid(), Type = "Revenue", Name = "Sales" }
        };
        var assets = accounts.Where(a => a.Type == "Asset").ToList();
        assets.Should().HaveCount(2);
    }

    [Fact]
    public void Filter_Products_By_Low_Stock()
    {
        var products = new List<ProductListDto>
        {
            new() { Id = Guid.NewGuid(), Name = "Widget A", TotalStock = 500, ReorderLevel = 50 },
            new() { Id = Guid.NewGuid(), Name = "Widget B", TotalStock = 10, ReorderLevel = 50 },
            new() { Id = Guid.NewGuid(), Name = "Widget C", TotalStock = 5, ReorderLevel = 50 },
            new() { Id = Guid.NewGuid(), Name = "Widget D", TotalStock = 200, ReorderLevel = 50 }
        };
        var lowStock = products.Where(p => p.IsLowStock).ToList();
        lowStock.Should().HaveCount(2);
    }

    [Fact]
    public void Filter_Customers_By_Industry()
    {
        var customers = new List<CustomerListDto>
        {
            new() { Id = Guid.NewGuid(), Industry = "Technology", Name = "TechCorp" },
            new() { Id = Guid.NewGuid(), Industry = "Manufacturing", Name = "MfgInc" },
            new() { Id = Guid.NewGuid(), Industry = "Technology", Name = "SoftCo" },
            new() { Id = Guid.NewGuid(), Industry = "Retail", Name = "RetailCo" }
        };
        var techCustomers = customers.Where(c => c.Industry == "Technology").ToList();
        techCustomers.Should().HaveCount(2);
    }

    [Fact]
    public void Filter_Projects_By_Status()
    {
        var projects = new List<ProjectListDto>
        {
            new() { Id = Guid.NewGuid(), Status = "Active", Name = "Project A" },
            new() { Id = Guid.NewGuid(), Status = "Completed", Name = "Project B" },
            new() { Id = Guid.NewGuid(), Status = "Active", Name = "Project C" },
            new() { Id = Guid.NewGuid(), Status = "OnHold", Name = "Project D" }
        };
        var activeProjects = projects.Where(p => p.Status == "Active").ToList();
        activeProjects.Should().HaveCount(2);
    }
}

public class DtoSortingTests
{
    [Fact]
    public void Sort_Employees_By_Name()
    {
        var employees = new List<EmployeeListDto>
        {
            new() { Id = Guid.NewGuid(), FirstName = "Charlie", LastName = "Brown" },
            new() { Id = Guid.NewGuid(), FirstName = "Alice", LastName = "Smith" },
            new() { Id = Guid.NewGuid(), FirstName = "Bob", LastName = "Jones" }
        };
        var sorted = employees.OrderBy(e => e.LastName).ThenBy(e => e.FirstName).ToList();
        sorted[0].FirstName.Should().Be("Bob");
        sorted[1].FirstName.Should().Be("Charlie");
        sorted[2].FirstName.Should().Be("Alice");
    }

    [Fact]
    public void Sort_Accounts_By_Code()
    {
        var accounts = new List<AccountListDto>
        {
            new() { Id = Guid.NewGuid(), Code = "3001", Name = "Equity" },
            new() { Id = Guid.NewGuid(), Code = "1001", Name = "Cash" },
            new() { Id = Guid.NewGuid(), Code = "2001", Name = "AP" }
        };
        var sorted = accounts.OrderBy(a => a.Code).ToList();
        sorted[0].Code.Should().Be("1001");
        sorted[1].Code.Should().Be("2001");
        sorted[2].Code.Should().Be("3001");
    }

    [Fact]
    public void Sort_Products_By_Price()
    {
        var products = new List<ProductListDto>
        {
            new() { Id = Guid.NewGuid(), Name = "Expensive", UnitPrice = 100m },
            new() { Id = Guid.NewGuid(), Name = "Cheap", UnitPrice = 10m },
            new() { Id = Guid.NewGuid(), Name = "Medium", UnitPrice = 50m }
        };
        var sorted = products.OrderBy(p => p.UnitPrice).ToList();
        sorted[0].Name.Should().Be("Cheap");
        sorted[1].Name.Should().Be("Medium");
        sorted[2].Name.Should().Be("Expensive");
    }

    [Fact]
    public void Sort_Projects_By_Budget()
    {
        var projects = new List<ProjectListDto>
        {
            new() { Id = Guid.NewGuid(), Name = "Small", Budget = 10000m },
            new() { Id = Guid.NewGuid(), Name = "Large", Budget = 500000m },
            new() { Id = Guid.NewGuid(), Name = "Medium", Budget = 100000m }
        };
        var sorted = projects.OrderByDescending(p => p.Budget).ToList();
        sorted[0].Name.Should().Be("Large");
        sorted[1].Name.Should().Be("Medium");
        sorted[2].Name.Should().Be("Small");
    }
}

public class DtoAggregationTests
{
    [Fact]
    public void Sum_Total_Orders_By_Customer()
    {
        var orders = new List<SalesOrderListDto>
        {
            new() { Id = Guid.NewGuid(), CustomerId = Guid.NewGuid(), TotalAmount = 1000m },
            new() { Id = Guid.NewGuid(), CustomerId = orders[0].CustomerId, TotalAmount = 500m },
            new() { Id = Guid.NewGuid(), CustomerId = Guid.NewGuid(), TotalAmount = 2000m }
        };
        var grouped = orders.GroupBy(o => o.CustomerId).Select(g => new { CustomerId = g.Key, Total = g.Sum(o => o.TotalAmount) }).ToList();
        grouped.Should().HaveCount(2);
    }

    [Fact]
    public void Count_Products_By_Category()
    {
        var products = new List<ProductListDto>
        {
            new() { Id = Guid.NewGuid(), Category = "Electronics" },
            new() { Id = Guid.NewGuid(), Category = "Clothing" },
            new() { Id = Guid.NewGuid(), Category = "Electronics" },
            new() { Id = Guid.NewGuid(), Category = "Clothing" },
            new() { Id = Guid.NewGuid(), Category = "Electronics" }
        };
        var grouped = products.GroupBy(p => p.Category).Select(g => new { Category = g.Key, Count = g.Count() }).ToList();
        var electronics = grouped.First(g => g.Category == "Electronics");
        electronics.Count.Should().Be(3);
    }

    [Fact]
    public void Calculate_Average_Order_Value()
    {
        var orders = new List<SalesOrderListDto>
        {
            new() { Id = Guid.NewGuid(), TotalAmount = 1000m },
            new() { Id = Guid.NewGuid(), TotalAmount = 2000m },
            new() { Id = Guid.NewGuid(), TotalAmount = 1500m }
        };
        var avg = orders.Average(o => o.TotalAmount);
        avg.Should().Be(1500m);
    }
}
