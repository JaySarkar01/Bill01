using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bill01.Migrations
{
    /// <inheritdoc />
    public partial class AddMultipleSalarySetupsSupport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "SalarySetups",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDefault",
                table: "SalarySetups",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "SalarySetups",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "Default Setup");

            // Delete existing salary slips to avoid foreign key constraint issues
            migrationBuilder.Sql("DELETE FROM SalarySlips");

            migrationBuilder.AddColumn<int>(
                name: "SalarySetupId",
                table: "SalarySlips",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateIndex(
                name: "IX_SalarySlips_SalarySetupId",
                table: "SalarySlips",
                column: "SalarySetupId");

            migrationBuilder.AddForeignKey(
                name: "FK_SalarySlips_SalarySetups_SalarySetupId",
                table: "SalarySlips",
                column: "SalarySetupId",
                principalTable: "SalarySetups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SalarySlips_SalarySetups_SalarySetupId",
                table: "SalarySlips");

            migrationBuilder.DropIndex(
                name: "IX_SalarySlips_SalarySetupId",
                table: "SalarySlips");

            migrationBuilder.DropColumn(
                name: "SalarySetupId",
                table: "SalarySlips");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "SalarySetups");

            migrationBuilder.DropColumn(
                name: "IsDefault",
                table: "SalarySetups");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "SalarySetups");
        }
    }
}
