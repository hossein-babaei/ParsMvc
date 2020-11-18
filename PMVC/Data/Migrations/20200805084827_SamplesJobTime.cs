using Microsoft.EntityFrameworkCore.Migrations;

namespace PMVC.Data.Migrations
{
    public partial class SamplesJobTime : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "JobTime",
                schema: "dbo",
                table: "Samples",
                maxLength: 256,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JobTime",
                schema: "dbo",
                table: "Samples");
        }
    }
}
