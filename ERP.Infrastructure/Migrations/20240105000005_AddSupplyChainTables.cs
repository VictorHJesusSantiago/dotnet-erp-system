using Microsoft.EntityFrameworkCore.Migrations;

namespace ERP.Infrastructure.Migrations;

public partial class AddSupplyChainTables : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(name: "Suppliers", columns: table => new
        {
            Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
            Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
            Status = table.Column<int>(type: "int", nullable: false),
            CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
            IsDeleted = table.Column<bool>(type: "bit", nullable: false)
        }, constraints: table => { table.PrimaryKey("PK_Suppliers", x => x.Id); });
        migrationBuilder.CreateTable(name: "PurchaseOrders", columns: table => new
        {
            Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            OrderNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
            SupplierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            Status = table.Column<int>(type: "int", nullable: false),
            TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
            CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: table => { table.PrimaryKey("PK_PurchaseOrders", x => x.Id); });
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Suppliers");
        migrationBuilder.DropTable(name: "PurchaseOrders");
    }
}
