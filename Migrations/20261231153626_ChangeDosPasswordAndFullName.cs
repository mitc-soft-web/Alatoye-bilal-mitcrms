using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MITCRMS.Migrations
{
    /// <inheritdoc />
    public partial class ChangeDosPasswordAndFullName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("c8f2e7bb-9f34-4b97-8b7c-1a5e46c77e42"),
                column: "DateCreated",
                value: new DateTime(2026, 12, 31, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("d2719e67-52f4-4f9c-bdb2-123456789abc"),
                column: "DateCreated",
                value: new DateTime(2026, 12, 31, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("c8f2e5ab-9f34-4b97-8b7c-1a5e86c77e42"),
                columns: new[] { "Email", "FirstName", "LastName", "PasswordHash" },
                values: new object[] { "dos@mitc.edu.ng", "Adams", "Gbadesere", "AQAAAAEAACcQAAAAELkE7XNeeeOe8OrxexyowBK5fYxK65FbOOBVCQmMoZm8N/P7/zIGIP9/ETEvwmr2Sw==" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: new Guid("c8f2e7bb-9f34-4b97-8b7c-1a5e46c77e42"),
                column: "DateCreated",
                value: new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("d2719e67-52f4-4f9c-bdb2-123456789abc"),
                column: "DateCreated",
                value: new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("c8f2e5ab-9f34-4b97-8b7c-1a5e86c77e42"),
                columns: new[] { "Email", "FirstName", "LastName", "PasswordHash" },
                values: new object[] { "Admin001@gmail.com", "SuperAdmin", "Mitcrms", "AQAAAAIAAYagAAAAEJjieFsJGM2Xgr+WpuS3juOABbBCvbqSvpym4WzP/SDMuvGz6qH+EFgm19l8SUHUGA==" });
        }
    }
}
