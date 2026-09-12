using Microsoft.EntityFrameworkCore.Migrations;

namespace ERP.Infrastructure.Migrations;

public partial class AddAuditTrailAndUserManagement : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(name: "Roles", columns: table => new
        {
            Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
            Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
            IsActive = table.Column<bool>(type: "bit", nullable: false),
            CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: table => { table.PrimaryKey("PK_Roles", x => x.Id); });
        migrationBuilder.CreateTable(name: "Permissions", columns: table => new
        {
            Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
            Module = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
            Action = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
            CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: table => { table.PrimaryKey("PK_Permissions", x => x.Id); });
        migrationBuilder.CreateTable(name: "AuditTrails", columns: table => new
        {
            Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            UserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
            Action = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
            EntityName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
            EntityId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
            Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
            CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: table => { table.PrimaryKey("PK_AuditTrails", x => x.Id); });
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Roles");
        migrationBuilder.DropTable(name: "Permissions");
        migrationBuilder.DropTable(name: "AuditTrails");
    }
}
