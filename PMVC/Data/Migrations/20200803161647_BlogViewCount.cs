using Microsoft.EntityFrameworkCore.Migrations;

namespace PMVC.Data.Migrations
{
    public partial class BlogViewCount : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "ViewCount",
                schema: "dbo",
                table: "Blog",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "ViewCount",
                schema: "dbo",
                table: "Blog",
                type: "int",
                nullable: true,
                oldClrType: typeof(int));
        }
    }
}
