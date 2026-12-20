using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BadmintonCourt.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBookingTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Note",
                table: "Bookings");

            migrationBuilder.AddColumn<int>(
                name: "BookingParentId",
                table: "Bookings",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_BookingParentId",
                table: "Bookings",
                column: "BookingParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Bookings_BookingParentId",
                table: "Bookings",
                column: "BookingParentId",
                principalTable: "Bookings",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Bookings_BookingParentId",
                table: "Bookings");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_BookingParentId",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "BookingParentId",
                table: "Bookings");

            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "Bookings",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);
        }
    }
}
