using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StudentEnrollment.Data.Migrations
{
    /// <inheritdoc />
    public partial class ExtendedUserTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "c00b7bb4-9528-411c-8101-d545364b46fe");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "faf0ce6e-174d-4c10-879e-40fc9a3ad935");

            migrationBuilder.AddColumn<int>(
                name: "EnrollmentID",
                table: "Enrollments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfBirth",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "33282853-0854-4756-bae0-c486cd001663", null, "Admin", "ADMIN" },
                    { "50f0a9d9-788a-430d-8a4c-a3092a4f2189", null, "User", "USER" }
                });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 1, 26, 14, 11, 25, 798, DateTimeKind.Local).AddTicks(3931), new DateTime(2026, 1, 26, 14, 11, 25, 801, DateTimeKind.Local).AddTicks(4462) });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 1, 26, 14, 11, 25, 801, DateTimeKind.Local).AddTicks(5698), new DateTime(2026, 1, 26, 14, 11, 25, 801, DateTimeKind.Local).AddTicks(5703) });

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_EnrollmentID",
                table: "Enrollments",
                column: "EnrollmentID");

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollments_Enrollments_EnrollmentID",
                table: "Enrollments",
                column: "EnrollmentID",
                principalTable: "Enrollments",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Enrollments_Enrollments_EnrollmentID",
                table: "Enrollments");

            migrationBuilder.DropIndex(
                name: "IX_Enrollments_EnrollmentID",
                table: "Enrollments");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "33282853-0854-4756-bae0-c486cd001663");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "50f0a9d9-788a-430d-8a4c-a3092a4f2189");

            migrationBuilder.DropColumn(
                name: "EnrollmentID",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "DateOfBirth",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "AspNetUsers");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "c00b7bb4-9528-411c-8101-d545364b46fe", null, "Admin", "ADMIN" },
                    { "faf0ce6e-174d-4c10-879e-40fc9a3ad935", null, "User", "USER" }
                });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 11, 26, 14, 13, 31, 245, DateTimeKind.Local).AddTicks(1716), new DateTime(2025, 11, 26, 14, 13, 31, 248, DateTimeKind.Local).AddTicks(515) });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2025, 11, 26, 14, 13, 31, 248, DateTimeKind.Local).AddTicks(1324), new DateTime(2025, 11, 26, 14, 13, 31, 248, DateTimeKind.Local).AddTicks(1330) });
        }
    }
}
