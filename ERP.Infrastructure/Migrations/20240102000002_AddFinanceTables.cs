using Microsoft.EntityFrameworkCore.Migrations;

namespace ERP.Infrastructure.Migrations;

public partial class AddFinanceTables : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(name: "Accounts", columns: table => new
        {
            Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
            Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
            Type = table.Column<int>(type: "int", nullable: false),
            SubType = table.Column<int>(type: "int", nullable: false),
            Balance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
            IsActive = table.Column<bool>(type: "bit", nullable: false),
            CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: table => { table.PrimaryKey("PK_Accounts", x => x.Id); });
        migrationBuilder.CreateTable(name: "JournalEntries", columns: table => new
        {
            Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            EntryNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
            EntryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
            Status = table.Column<int>(type: "int", nullable: false),
            TotalDebit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
            TotalCredit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
            CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
        }, constraints: table => { table.PrimaryKey("PK_JournalEntries", x => x.Id); });
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Accounts");
        migrationBuilder.DropTable(name: "JournalEntries");
    }
}
