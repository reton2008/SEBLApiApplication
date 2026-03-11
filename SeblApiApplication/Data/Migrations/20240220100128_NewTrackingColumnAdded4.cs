using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DbConnection.Data.Migrations
{
    /// <inheritdoc />
    public partial class NewTrackingColumnAdded4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AUTH_1ST_BY",
                table: "AspNetUsers",
                type: "NVARCHAR2(2000)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AUTH_1ST_DT",
                table: "AspNetUsers",
                type: "TIMESTAMP(7)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "AUTH_2ND_BY",
                table: "AspNetUsers",
                type: "NVARCHAR2(2000)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AUTH_2ND_DT",
                table: "AspNetUsers",
                type: "TIMESTAMP(7)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "AUTH_STATUS_ID",
                table: "AspNetUsers",
                type: "NVARCHAR2(2000)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MAKE_BY",
                table: "AspNetUsers",
                type: "NVARCHAR2(2000)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "MAKE_DT",
                table: "AspNetUsers",
                type: "TIMESTAMP(7)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AUTH_1ST_BY",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "AUTH_1ST_DT",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "AUTH_2ND_BY",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "AUTH_2ND_DT",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "AUTH_STATUS_ID",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "MAKE_BY",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "MAKE_DT",
                table: "AspNetUsers");
        }
    }
}
