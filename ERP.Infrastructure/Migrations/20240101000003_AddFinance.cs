using Microsoft.EntityFrameworkCore.Migrations;

namespace ERP.Infrastructure.Migrations;

public partial class AddFinance : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(name: "Accounts", columns: table => new
        {
            Id = table.Column<Guid>(nullable: false),
            Code = table.Column<string>(maxLength: 50, nullable: false),
            Name = table.Column<string>(maxLength: 200, nullable: false),
            Type = table.Column<int>(nullable: false),
            SubType = table.Column<int>(nullable: false),
            Balance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
            ParentAccountId = table.Column<Guid>(nullable: true),
            IsActive = table.Column<bool>(nullable: false, defaultValue: true)
        }, constraints: table =>
        {
            table.PrimaryKey("PK_Accounts", x => x.Id);
            table.ForeignKey("FK_Accounts_Accounts_ParentAccountId", x => x.ParentAccountId, principalTable: "Accounts", principalColumn: "Id");
        });
        migrationBuilder.CreateTable(name: "JournalEntries", columns: table => new
        {
            Id = table.Column<Guid>(nullable: false),
            EntryNumber = table.Column<string>(maxLength: 50, nullable: false),
            EntryDate = table.Column<DateTime>(nullable: false),
            Description = table.Column<string>(nullable: false),
            TotalDebit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
            TotalCredit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
            Status = table.Column<int>(nullable: false)
        }, constraints: table => { table.PrimaryKey("PK_JournalEntries", x => x.Id); });
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "JournalEntries");
        migrationBuilder.DropTable(name: "Accounts");
    }
}
