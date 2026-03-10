using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StudentEnrollment.Data.Migrations
{
    /// <inheritdoc />
    public partial class UserRolesExtended : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "33282853-0854-4756-bae0-c486cd001663");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "50f0a9d9-788a-430d-8a4c-a3092a4f2189");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateOfBirth",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "29287f8f-5025-494b-8aee-ca419d683ad3", null, "User", "USER" },
                    { "83a4c84e-8c67-4d07-8cb9-7ec0fadfc4b3", null, "Admin", "ADMIN" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "DateOfBirth", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "3f4631bd-f907-44ß9-b416-ba356312e659", 0, "b89af2d1-8491-4018-9974-1c1f458a2806", null, "schooluser@localhost.com", true, "School", "User", false, null, "SCHOOLUSER@LOCALHOST.COM", null, "AQAAAAIAAYagAAAAEAXnZQY87yEuV0iY2Y5mRudTwuXjYPqHkrIA8TeEVLsqWHK4oozpLtU+k5IiQWYM5Q==", null, false, "b17b334e-43a5-42c7-8e06-2dfb01c4974f", false, "schooluser" },
                    { "408aa845-3d84-4421-8342-7269ec64d949", 0, "bf7f7f56-1622-49e7-9568-d465aa4210bb", null, "schooladmin@localhost.com", true, "School", "Admin", false, null, "SCHOOLADMIN@LOCALHOST.COM", null, "AQAAAAIAAYagAAAAENZ3tPiJvkJxDaiVgs8Y0H/8CRivViNCxsKKD4RHe/fQUCgyA+vVYXI4mlj2e6S0Vg==", null, false, "0822c48d-d639-45d9-9361-63c7c8f04c0f", false, "schooladmin" }
                });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 1, 30, 11, 44, 26, 431, DateTimeKind.Local).AddTicks(5915), new DateTime(2026, 1, 30, 11, 44, 26, 434, DateTimeKind.Local).AddTicks(4062) });

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedDate", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 1, 30, 11, 44, 26, 434, DateTimeKind.Local).AddTicks(4889), new DateTime(2026, 1, 30, 11, 44, 26, 434, DateTimeKind.Local).AddTicks(4896) });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { "29287f8f-5025-494b-8aee-ca419d683ad3", "3f4631bd-f907-44ß9-b416-ba356312e659" },
                    { "83a4c84e-8c67-4d07-8cb9-7ec0fadfc4b3", "408aa845-3d84-4421-8342-7269ec64d949" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "29287f8f-5025-494b-8aee-ca419d683ad3", "3f4631bd-f907-44ß9-b416-ba356312e659" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "83a4c84e-8c67-4d07-8cb9-7ec0fadfc4b3", "408aa845-3d84-4421-8342-7269ec64d949" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "29287f8f-5025-494b-8aee-ca419d683ad3");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "83a4c84e-8c67-4d07-8cb9-7ec0fadfc4b3");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3f4631bd-f907-44ß9-b416-ba356312e659");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "408aa845-3d84-4421-8342-7269ec64d949");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateOfBirth",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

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
        }
    }
}
