using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArchiveWebsite_Server.Migrations
{
    /// <inheritdoc />
    public partial class Initial2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Software",
                keyColumn: "Id",
                keyValue: new Guid("237bfa93-2625-4651-b227-01e15c3da197"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 1, 14, 7, 34, 10, DateTimeKind.Local).AddTicks(9150), new DateTime(2026, 11, 1, 14, 7, 34, 19, DateTimeKind.Local).AddTicks(2458) });

            migrationBuilder.UpdateData(
                table: "Software",
                keyColumn: "Id",
                keyValue: new Guid("5903b9ff-8488-4794-b2e1-eddf6130b7c6"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 1, 14, 7, 34, 19, DateTimeKind.Local).AddTicks(3604), new DateTime(2026, 11, 1, 14, 7, 34, 19, DateTimeKind.Local).AddTicks(3605) });

            migrationBuilder.UpdateData(
                table: "Software",
                keyColumn: "Id",
                keyValue: new Guid("5a1ce126-c974-4e90-9f49-c9564c9491d4"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 1, 14, 7, 34, 19, DateTimeKind.Local).AddTicks(3596), new DateTime(2026, 11, 1, 14, 7, 34, 19, DateTimeKind.Local).AddTicks(3601) });

            migrationBuilder.UpdateData(
                table: "SoftwareVersion",
                keyColumn: "Id",
                keyValue: new Guid("227ed8b6-1ec5-4212-bd07-c56cf1f761a3"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 1, 14, 7, 34, 19, DateTimeKind.Local).AddTicks(6736));

            migrationBuilder.UpdateData(
                table: "SoftwareVersion",
                keyColumn: "Id",
                keyValue: new Guid("51a98b8b-fc66-4e37-9f2b-490452a40cfa"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 1, 14, 7, 34, 19, DateTimeKind.Local).AddTicks(6334));

            migrationBuilder.UpdateData(
                table: "SoftwareVersion",
                keyColumn: "Id",
                keyValue: new Guid("ca7ed936-f26d-4415-b346-310115477482"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 1, 14, 7, 34, 19, DateTimeKind.Local).AddTicks(6741));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Software",
                keyColumn: "Id",
                keyValue: new Guid("237bfa93-2625-4651-b227-01e15c3da197"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 1, 13, 47, 1, 816, DateTimeKind.Local).AddTicks(2832), new DateTime(2026, 11, 1, 13, 47, 1, 823, DateTimeKind.Local).AddTicks(6481) });

            migrationBuilder.UpdateData(
                table: "Software",
                keyColumn: "Id",
                keyValue: new Guid("5903b9ff-8488-4794-b2e1-eddf6130b7c6"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 1, 13, 47, 1, 823, DateTimeKind.Local).AddTicks(7424), new DateTime(2026, 11, 1, 13, 47, 1, 823, DateTimeKind.Local).AddTicks(7425) });

            migrationBuilder.UpdateData(
                table: "Software",
                keyColumn: "Id",
                keyValue: new Guid("5a1ce126-c974-4e90-9f49-c9564c9491d4"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 1, 13, 47, 1, 823, DateTimeKind.Local).AddTicks(7417), new DateTime(2026, 11, 1, 13, 47, 1, 823, DateTimeKind.Local).AddTicks(7421) });

            migrationBuilder.UpdateData(
                table: "SoftwareVersion",
                keyColumn: "Id",
                keyValue: new Guid("227ed8b6-1ec5-4212-bd07-c56cf1f761a3"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 1, 13, 47, 1, 824, DateTimeKind.Local).AddTicks(65));

            migrationBuilder.UpdateData(
                table: "SoftwareVersion",
                keyColumn: "Id",
                keyValue: new Guid("51a98b8b-fc66-4e37-9f2b-490452a40cfa"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 1, 13, 47, 1, 823, DateTimeKind.Local).AddTicks(9671));

            migrationBuilder.UpdateData(
                table: "SoftwareVersion",
                keyColumn: "Id",
                keyValue: new Guid("ca7ed936-f26d-4415-b346-310115477482"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 1, 13, 47, 1, 824, DateTimeKind.Local).AddTicks(70));
        }
    }
}
