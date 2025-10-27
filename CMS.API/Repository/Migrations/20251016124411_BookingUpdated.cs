using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS.Repository.Migrations
{
    /// <inheritdoc />
    public partial class BookingUpdated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "BookingDate",
                table: "BookedTables",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<TimeOnly>(
                name: "EndTime",
                table: "BookedTables",
                type: "time without time zone",
                nullable: false,
                defaultValue: new TimeOnly(0, 0, 0));

            migrationBuilder.AddColumn<TimeOnly>(
                name: "StartTime",
                table: "BookedTables",
                type: "time without time zone",
                nullable: false,
                defaultValue: new TimeOnly(0, 0, 0));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BookingDate",
                table: "BookedTables");

            migrationBuilder.DropColumn(
                name: "EndTime",
                table: "BookedTables");

            migrationBuilder.DropColumn(
                name: "StartTime",
                table: "BookedTables");
        }
    }
}
