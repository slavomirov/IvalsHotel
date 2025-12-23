using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IvalsHotel.Migrations
{
    /// <inheritdoc />
    public partial class ClaudeTets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Season",
                table: "Tires",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Tires",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Logs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tires_Available",
                table: "Tires",
                column: "Available");

            migrationBuilder.CreateIndex(
                name: "IX_Tires_Dimensions",
                table: "Tires",
                columns: new[] { "Width", "Height", "RimSize" });

            migrationBuilder.CreateIndex(
                name: "IX_Tires_Season",
                table: "Tires",
                column: "Season");

            migrationBuilder.CreateIndex(
                name: "IX_Logs_Date",
                table: "Logs",
                column: "Date");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Tires_Available",
                table: "Tires");

            migrationBuilder.DropIndex(
                name: "IX_Tires_Dimensions",
                table: "Tires");

            migrationBuilder.DropIndex(
                name: "IX_Tires_Season",
                table: "Tires");

            migrationBuilder.DropIndex(
                name: "IX_Logs_Date",
                table: "Logs");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Logs");

            migrationBuilder.AlterColumn<string>(
                name: "Season",
                table: "Tires",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Tires",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);
        }
    }
}
