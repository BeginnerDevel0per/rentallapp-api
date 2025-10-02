using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RentallApp.Repository.Migrations
{
    /// <inheritdoc />
    public partial class mig5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Rentals_RenterId",
                table: "Rentals",
                column: "RenterId");

            migrationBuilder.AddForeignKey(
                name: "FK_Rentals_Users_RenterId",
                table: "Rentals",
                column: "RenterId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rentals_Users_RenterId",
                table: "Rentals");

            migrationBuilder.DropIndex(
                name: "IX_Rentals_RenterId",
                table: "Rentals");
        }
    }
}
