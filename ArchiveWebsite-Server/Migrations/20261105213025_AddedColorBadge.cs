using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArchiveWebsite_Server.Migrations
{
    /// <inheritdoc />
    public partial class AddedColorBadge : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BackgroundColor",
                table: "Category",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TextColor",
                table: "Category",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("2d5b3540-16ad-45b1-9dd0-59d75933730f"),
                columns: new[] { "BackgroundColor", "TextColor" },
                values: new object[] { "#C98EED", "#000000" });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("858b8131-d426-486b-8d5b-f8c7feb348f5"),
                columns: new[] { "BackgroundColor", "TextColor" },
                values: new object[] { "#87007E", "#000000" });

            migrationBuilder.UpdateData(
                table: "Category",
                keyColumn: "Id",
                keyValue: new Guid("e0e98c65-16de-4f2d-b2d8-731266f0d2d5"),
                columns: new[] { "BackgroundColor", "TextColor" },
                values: new object[] { "#0D21E0", "#FFFFFF" });

            migrationBuilder.UpdateData(
                table: "Software",
                keyColumn: "Id",
                keyValue: new Guid("237bfa93-2625-4651-b227-01e15c3da197"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 5, 13, 30, 25, 70, DateTimeKind.Local).AddTicks(2410), new DateTime(2026, 11, 5, 13, 30, 25, 77, DateTimeKind.Local).AddTicks(4612) });

            migrationBuilder.UpdateData(
                table: "Software",
                keyColumn: "Id",
                keyValue: new Guid("5903b9ff-8488-4794-b2e1-eddf6130b7c6"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 5, 13, 30, 25, 77, DateTimeKind.Local).AddTicks(5494), new DateTime(2026, 11, 5, 13, 30, 25, 77, DateTimeKind.Local).AddTicks(5496) });

            migrationBuilder.UpdateData(
                table: "Software",
                keyColumn: "Id",
                keyValue: new Guid("5a1ce126-c974-4e90-9f49-c9564c9491d4"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 5, 13, 30, 25, 77, DateTimeKind.Local).AddTicks(5487), new DateTime(2026, 11, 5, 13, 30, 25, 77, DateTimeKind.Local).AddTicks(5492) });

            migrationBuilder.UpdateData(
                table: "SoftwareVersion",
                keyColumn: "Id",
                keyValue: new Guid("227ed8b6-1ec5-4212-bd07-c56cf1f761a3"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 5, 13, 30, 25, 77, DateTimeKind.Local).AddTicks(7915));

            migrationBuilder.UpdateData(
                table: "SoftwareVersion",
                keyColumn: "Id",
                keyValue: new Guid("51a98b8b-fc66-4e37-9f2b-490452a40cfa"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 5, 13, 30, 25, 77, DateTimeKind.Local).AddTicks(7523));

            migrationBuilder.UpdateData(
                table: "SoftwareVersion",
                keyColumn: "Id",
                keyValue: new Guid("ca7ed936-f26d-4415-b346-310115477482"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 5, 13, 30, 25, 77, DateTimeKind.Local).AddTicks(7919));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BackgroundColor",
                table: "Category");

            migrationBuilder.DropColumn(
                name: "TextColor",
                table: "Category");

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
    }
}
