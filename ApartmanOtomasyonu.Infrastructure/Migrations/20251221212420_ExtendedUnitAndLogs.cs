using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ApartmanOtomasyonu.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ExtendedUnitAndLogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Contracts_Users_TenantId",
                table: "Contracts");

            migrationBuilder.DropColumn(
                name: "Floor",
                table: "Units");

            migrationBuilder.AddColumn<int>(
                name: "BathroomCount",
                table: "Units",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "FloorNumber",
                table: "Units",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "HasBalcony",
                table: "Units",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasElevator",
                table: "Units",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasParking",
                table: "Units",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsForRent",
                table: "Units",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsForSale",
                table: "Units",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "RentPrice",
                table: "Units",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RoomCount",
                table: "Units",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "SalePrice",
                table: "Units",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SquareMeters",
                table: "Units",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<long>(
                name: "OwnerId",
                table: "Contracts",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<int>(
                name: "PaymentDay",
                table: "Contracts",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "Apartments",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "District",
                table: "Apartments",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TotalFloors",
                table: "Apartments",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "YearBuilt",
                table: "Apartments",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "SystemLogs",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<long>(type: "bigint", nullable: true),
                    UserName = table.Column<string>(type: "text", nullable: false),
                    Action = table.Column<string>(type: "text", nullable: false),
                    EntityType = table.Column<string>(type: "text", nullable: false),
                    EntityId = table.Column<long>(type: "bigint", nullable: true),
                    OldValue = table.Column<string>(type: "text", nullable: true),
                    NewValue = table.Column<string>(type: "text", nullable: true),
                    IpAddress = table.Column<string>(type: "text", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemLogs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_OwnerId",
                table: "Contracts",
                column: "OwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Contracts_Users_OwnerId",
                table: "Contracts",
                column: "OwnerId",
                principalSchema: "apartman",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Contracts_Users_TenantId",
                table: "Contracts",
                column: "TenantId",
                principalSchema: "apartman",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Contracts_Users_OwnerId",
                table: "Contracts");

            migrationBuilder.DropForeignKey(
                name: "FK_Contracts_Users_TenantId",
                table: "Contracts");

            migrationBuilder.DropTable(
                name: "SystemLogs");

            migrationBuilder.DropIndex(
                name: "IX_Contracts_OwnerId",
                table: "Contracts");

            migrationBuilder.DropColumn(
                name: "BathroomCount",
                table: "Units");

            migrationBuilder.DropColumn(
                name: "FloorNumber",
                table: "Units");

            migrationBuilder.DropColumn(
                name: "HasBalcony",
                table: "Units");

            migrationBuilder.DropColumn(
                name: "HasElevator",
                table: "Units");

            migrationBuilder.DropColumn(
                name: "HasParking",
                table: "Units");

            migrationBuilder.DropColumn(
                name: "IsForRent",
                table: "Units");

            migrationBuilder.DropColumn(
                name: "IsForSale",
                table: "Units");

            migrationBuilder.DropColumn(
                name: "RentPrice",
                table: "Units");

            migrationBuilder.DropColumn(
                name: "RoomCount",
                table: "Units");

            migrationBuilder.DropColumn(
                name: "SalePrice",
                table: "Units");

            migrationBuilder.DropColumn(
                name: "SquareMeters",
                table: "Units");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "Contracts");

            migrationBuilder.DropColumn(
                name: "PaymentDay",
                table: "Contracts");

            migrationBuilder.DropColumn(
                name: "City",
                table: "Apartments");

            migrationBuilder.DropColumn(
                name: "District",
                table: "Apartments");

            migrationBuilder.DropColumn(
                name: "TotalFloors",
                table: "Apartments");

            migrationBuilder.DropColumn(
                name: "YearBuilt",
                table: "Apartments");

            migrationBuilder.AddColumn<string>(
                name: "Floor",
                table: "Units",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_Contracts_Users_TenantId",
                table: "Contracts",
                column: "TenantId",
                principalSchema: "apartman",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
