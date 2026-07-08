using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bill01.Migrations
{
    /// <inheritdoc />
    public partial class RemoveDescriptionAndIsDefault : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "SalarySetups");

            migrationBuilder.DropColumn(
                name: "IsDefault",
                table: "SalarySetups");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
        }
    }
}
