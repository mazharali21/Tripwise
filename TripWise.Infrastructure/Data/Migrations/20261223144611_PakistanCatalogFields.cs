using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TripWise.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class PakistanCatalogFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "CatalogItemId",
                table: "SavedPlaces",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "DestinationId",
                table: "SavedPlaces",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Rating",
                table: "Restaurants",
                type: "decimal(3,1)",
                precision: 3,
                scale: 1,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Altitude",
                table: "Destinations",
                type: "varchar(50)",
                maxLength: 50,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "BestSeason",
                table: "Destinations",
                type: "varchar(80)",
                maxLength: 80,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "Destinations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CreatedAt",
                table: "Destinations",
                type: "datetime(6)",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP(6)");

            migrationBuilder.AddColumn<decimal>(
                name: "EstimatedCost",
                table: "Destinations",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "IdealDuration",
                table: "Destinations",
                type: "varchar(50)",
                maxLength: 50,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<decimal>(
                name: "Rating",
                table: "Destinations",
                type: "decimal(3,1)",
                precision: 3,
                scale: 1,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BestTimeToVisit",
                table: "Attractions",
                type: "varchar(80)",
                maxLength: 80,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_SavedPlaces_DestinationId",
                table: "SavedPlaces",
                column: "DestinationId");

            migrationBuilder.CreateIndex(
                name: "IX_SavedPlaces_UserId_DestinationId",
                table: "SavedPlaces",
                columns: new[] { "UserId", "DestinationId" },
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_SavedPlaces_ExactlyOneTarget",
                table: "SavedPlaces",
                sql: "(`CatalogItemId` IS NULL) <> (`DestinationId` IS NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_Destinations_CategoryId",
                table: "Destinations",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Destinations_Categories_CategoryId",
                table: "Destinations",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SavedPlaces_Destinations_DestinationId",
                table: "SavedPlaces",
                column: "DestinationId",
                principalTable: "Destinations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Destinations_Categories_CategoryId",
                table: "Destinations");

            migrationBuilder.DropForeignKey(
                name: "FK_SavedPlaces_Destinations_DestinationId",
                table: "SavedPlaces");

            migrationBuilder.DropIndex(
                name: "IX_SavedPlaces_DestinationId",
                table: "SavedPlaces");

            migrationBuilder.DropIndex(
                name: "IX_SavedPlaces_UserId_DestinationId",
                table: "SavedPlaces");

            migrationBuilder.DropCheckConstraint(
                name: "CK_SavedPlaces_ExactlyOneTarget",
                table: "SavedPlaces");

            migrationBuilder.DropIndex(
                name: "IX_Destinations_CategoryId",
                table: "Destinations");

            migrationBuilder.DropColumn(
                name: "DestinationId",
                table: "SavedPlaces");

            migrationBuilder.DropColumn(
                name: "Rating",
                table: "Restaurants");

            migrationBuilder.DropColumn(
                name: "Altitude",
                table: "Destinations");

            migrationBuilder.DropColumn(
                name: "BestSeason",
                table: "Destinations");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Destinations");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Destinations");

            migrationBuilder.DropColumn(
                name: "EstimatedCost",
                table: "Destinations");

            migrationBuilder.DropColumn(
                name: "IdealDuration",
                table: "Destinations");

            migrationBuilder.DropColumn(
                name: "Rating",
                table: "Destinations");

            migrationBuilder.DropColumn(
                name: "BestTimeToVisit",
                table: "Attractions");

            migrationBuilder.AlterColumn<int>(
                name: "CatalogItemId",
                table: "SavedPlaces",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
