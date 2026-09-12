using Microsoft.EntityFrameworkCore.Migrations;

namespace ERP.Infrastructure.Migrations;

public partial class AddIntegrationTables : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(name: "ExternalSystems", columns: table => new
        {
            Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
            Type = table.Column<int>(type: "int", nullable: false),
            BaseUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
            Status = table.Column<int>(type: "int", nullable: false),
            IsActive = table.Column<bool>(type: "bit", nullable: false),
            CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: table => { table.PrimaryKey("PK_ExternalSystems", x => x.Id); });
        migrationBuilder.CreateTable(name: "SyncLogs", columns: table => new
        {
            Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            ExternalSystemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            EntityType = table.Column<string>(type: "nvarchar(max)", nullable: false),
            Status = table.Column<int>(type: "int", nullable: false),
            StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
            RecordsProcessed = table.Column<int>(type: "int", nullable: false),
            CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: table => { table.PrimaryKey("PK_SyncLogs", x => x.Id); });
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "ExternalSystems");
        migrationBuilder.DropTable(name: "SyncLogs");
    }
}
