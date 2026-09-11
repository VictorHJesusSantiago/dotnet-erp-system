using Microsoft.EntityFrameworkCore.Migrations;

namespace ERP.Infrastructure.Migrations;

public partial class AddEmployees : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(name: "Employees", columns: table => new
        {
            Id = table.Column<Guid>(nullable: false),
            EmployeeCode = table.Column<string>(maxLength: 50, nullable: false),
            FirstName = table.Column<string>(maxLength: 100, nullable: false),
            LastName = table.Column<string>(maxLength: 100, nullable: false),
            Email = table.Column<string>(maxLength: 200, nullable: false),
            PhoneNumber = table.Column<string>(nullable: false),
            HireDate = table.Column<DateTime>(nullable: false),
            DepartmentId = table.Column<Guid>(nullable: false),
            PositionId = table.Column<Guid>(nullable: false),
            Status = table.Column<int>(nullable: false),
            IsDeleted = table.Column<bool>(nullable: false, defaultValue: false)
        }, constraints: table =>
        {
            table.PrimaryKey("PK_Employees", x => x.Id);
            table.ForeignKey("FK_Employees_Departments_DepartmentId", x => x.DepartmentId, principalTable: "Departments", principalColumn: "Id");
            table.ForeignKey("FK_Employees_Positions_PositionId", x => x.PositionId, principalTable: "Positions", principalColumn: "Id");
        });
    }
    protected override void Down(MigrationBuilder migrationBuilder) { migrationBuilder.DropTable(name: "Employees"); }
}
