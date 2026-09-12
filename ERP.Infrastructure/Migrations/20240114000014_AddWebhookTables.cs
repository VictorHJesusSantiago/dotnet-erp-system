using Microsoft.EntityFrameworkCore.Migrations;

namespace ERP.Infrastructure.Migrations;

public partial class AddWebhookTables : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(name: "Webhooks", columns: table => new
        {
            Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            ExternalSystemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
            Url = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
            EventType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
            IsActive = table.Column<bool>(type: "bit", nullable: false),
            CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: table => { table.PrimaryKey("PK_Webhooks", x => x.Id); });
        migrationBuilder.CreateTable(name: "APIConnectors", columns: table => new
        {
            Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            ExternalSystemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
            Endpoint = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
            Method = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
            IsActive = table.Column<bool>(type: "bit", nullable: false),
            CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: table => { table.PrimaryKey("PK_APIConnectors", x => x.Id); });
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Webhooks");
        migrationBuilder.DropTable(name: "APIConnectors");
    }
}
