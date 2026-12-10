using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelManagementSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SplitReservationMoneyColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Currency",
                table: "Reservations",
                newName: "TotalAmount_Currency");

            migrationBuilder.RenameColumn(
                name: "Amount",
                table: "Reservations",
                newName: "TotalAmount_Amount");

            migrationBuilder.AddColumn<decimal>(
                name: "BasePricePerNight_Amount",
                table: "Reservations",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "BasePricePerNight_Currency",
                table: "Reservations",
                type: "nchar(3)",
                fixedLength: true,
                maxLength: 3,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BasePricePerNight_Amount",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "BasePricePerNight_Currency",
                table: "Reservations");

            migrationBuilder.RenameColumn(
                name: "TotalAmount_Currency",
                table: "Reservations",
                newName: "Currency");

            migrationBuilder.RenameColumn(
                name: "TotalAmount_Amount",
                table: "Reservations",
                newName: "Amount");
        }
    }
}
