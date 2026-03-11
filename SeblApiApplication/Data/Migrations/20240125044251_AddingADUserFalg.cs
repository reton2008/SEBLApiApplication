using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DbConnection.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddingADUserFalg : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IsAdUser",
                table: "AspNetUsers",
                type: "NUMBER(10)",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAdUser",
                table: "AspNetUsers");
        }
    }
}
