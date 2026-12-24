using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BL_Room_Reservation.Migrations
{
    /// <inheritdoc />
    public partial class AddCurrency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Currency",
                table: "EventSessions",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: false,
                defaultValue: "EUR");

            migrationBuilder.AddColumn<string>(
                name: "Currency",
                table: "Events",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Currency",
                table: "EventSessions");

            migrationBuilder.DropColumn(
                name: "Currency",
                table: "Events");
        }
    }
}
