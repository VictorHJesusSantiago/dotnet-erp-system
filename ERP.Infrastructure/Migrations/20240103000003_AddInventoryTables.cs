using Microsoft.EntityFrameworkCore.Migrations;

namespace ERP.Infrastructure.Migrations;

public partial class AddInventoryTables : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(name: "Products", columns: table => new
        {
            Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            SKU = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
            Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
            CostPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
            SellingPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
            Status = table.Column<int>(type: "int", nullable: false),
            CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
            IsDeleted = table.Column<bool>(type: "bit", nullable: false)
        }, constraints: table => { table.PrimaryKey("PK_Products", x => x.Id); });
        migrationBuilder.CreateTable(name: "Warehouses", columns: table => new
        {
            Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
            Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
            Status = table.Column<int>(type: "int", nullable: false),
            CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: table => { table.PrimaryKey("PK_Warehouses", x => x.Id); });
        migrationBuilder.CreateTable(name: "Stocks", columns: table => new
        {
            Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            WarehouseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            QuantityOnHand = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
            UnitCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
            CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: table => { table.PrimaryKey("PK_Stocks", x => x.Id); });
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Products");
        migrationBuilder.DropTable(name: "Warehouses");
        migrationBuilder.DropTable(name: "Stocks");
    }
}
