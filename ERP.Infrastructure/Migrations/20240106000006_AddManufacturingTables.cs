using Microsoft.EntityFrameworkCore.Migrations;

namespace ERP.Infrastructure.Migrations;

public partial class AddManufacturingTables : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(name: "BillsOfMaterial", columns: table => new
        {
            Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
            Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
            Status = table.Column<int>(type: "int", nullable: false),
            CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: table => { table.PrimaryKey("PK_BillsOfMaterial", x => x.Id); });
        migrationBuilder.CreateTable(name: "WorkOrders", columns: table => new
        {
            Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            OrderNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
            Status = table.Column<int>(type: "int", nullable: false),
            PlannedQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
            CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: table => { table.PrimaryKey("PK_WorkOrders", x => x.Id); });
        migrationBuilder.CreateTable(name: "WorkCenters", columns: table => new
        {
            Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
            Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
            Status = table.Column<int>(type: "int", nullable: false),
            CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: table => { table.PrimaryKey("PK_WorkCenters", x => x.Id); });
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "BillsOfMaterial");
        migrationBuilder.DropTable(name: "WorkOrders");
        migrationBuilder.DropTable(name: "WorkCenters");
    }
}
