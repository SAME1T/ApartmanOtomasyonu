using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApartmanOtomasyonu.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMonthlyDuesToContract : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            /*migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "Contracts",
                type: "boolean",
                nullable: false,
                defaultValue: false);*/

            migrationBuilder.AddColumn<decimal>(
                name: "MonthlyDues",
                table: "Contracts",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            /*migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Contracts",
                type: "integer",
                nullable: false,
                defaultValue: 0);*/

            /*migrationBuilder.AddColumn<int>(
                name: "TargetRole",
                table: "Announcements",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "TargetUnitId",
                table: "Announcements",
                type: "bigint",
                nullable: true);*/
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            /*migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "Contracts");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Contracts");*/

            migrationBuilder.DropColumn(
                name: "MonthlyDues",
                table: "Contracts");

            /*migrationBuilder.DropColumn(
                name: "TargetRole",
                table: "Announcements");

            migrationBuilder.DropColumn(
                name: "TargetUnitId",
                table: "Announcements");*/
        }
    }
}
