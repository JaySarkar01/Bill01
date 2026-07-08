using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bill01.Migrations
{
    /// <inheritdoc />
    public partial class EmployeeSalaryAssignment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "BasicSalary",
                table: "Employees",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "SalarySetupId",
                table: "Employees",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_SalarySetupId",
                table: "Employees",
                column: "SalarySetupId");

            migrationBuilder.AddForeignKey(
                name: "FK_Employees_SalarySetups_SalarySetupId",
                table: "Employees",
                column: "SalarySetupId",
                principalTable: "SalarySetups",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Employees_SalarySetups_SalarySetupId",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Employees_SalarySetupId",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "BasicSalary",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "SalarySetupId",
                table: "Employees");
        }
    }
}
