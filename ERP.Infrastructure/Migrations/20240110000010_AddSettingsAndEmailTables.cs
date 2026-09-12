using Microsoft.EntityFrameworkCore.Migrations;

namespace ERP.Infrastructure.Migrations;

public partial class AddSettingsAndEmailTables : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(name: "Companies", columns: table => new
        {
            Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
            TaxId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
            CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: table => { table.PrimaryKey("PK_Companies", x => x.Id); });
        migrationBuilder.CreateTable(name: "GlobalSettings", columns: table => new
        {
            Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            Key = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
            Value = table.Column<string>(type: "nvarchar(max)", nullable: false),
            Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
            CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: table => { table.PrimaryKey("PK_GlobalSettings", x => x.Id); });
        migrationBuilder.CreateTable(name: "EmailTemplates", columns: table => new
        {
            Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
            Subject = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
            Body = table.Column<string>(type: "nvarchar(max)", nullable: false),
            IsActive = table.Column<bool>(type: "bit", nullable: false),
            CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: table => { table.PrimaryKey("PK_EmailTemplates", x => x.Id); });
        migrationBuilder.CreateTable(name: "Notifications", columns: table => new
        {
            Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
            Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
            Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
            IsRead = table.Column<bool>(type: "bit", nullable: false),
            CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: table => { table.PrimaryKey("PK_Notifications", x => x.Id); });
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Companies");
        migrationBuilder.DropTable(name: "GlobalSettings");
        migrationBuilder.DropTable(name: "EmailTemplates");
        migrationBuilder.DropTable(name: "Notifications");
    }
}
