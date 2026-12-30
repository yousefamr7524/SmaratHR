using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmaratHR.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class updatSalaryStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "LateDeductionPerMinute",
                table: "SalaryStructures",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "LeaveDeductionPerDay",
                table: "SalaryStructures",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "OvertimeRatePerMinute",
                table: "SalaryStructures",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LateDeductionPerMinute",
                table: "SalaryStructures");

            migrationBuilder.DropColumn(
                name: "LeaveDeductionPerDay",
                table: "SalaryStructures");

            migrationBuilder.DropColumn(
                name: "OvertimeRatePerMinute",
                table: "SalaryStructures");
        }
    }
}
