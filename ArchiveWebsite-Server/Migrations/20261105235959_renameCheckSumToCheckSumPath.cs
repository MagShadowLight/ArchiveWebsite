using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArchiveWebsite_Server.Migrations
{
    /// <inheritdoc />
    public partial class renameCheckSumToCheckSumPath : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CheckSum",
                table: "VersionFile",
                newName: "CheckSumPath");

            migrationBuilder.UpdateData(
                table: "Software",
                keyColumn: "Id",
                keyValue: new Guid("237bfa93-2625-4651-b227-01e15c3da197"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 5, 15, 59, 58, 881, DateTimeKind.Local).AddTicks(6227), new DateTime(2026, 11, 5, 15, 59, 58, 888, DateTimeKind.Local).AddTicks(6947) });

            migrationBuilder.UpdateData(
                table: "Software",
                keyColumn: "Id",
                keyValue: new Guid("5903b9ff-8488-4794-b2e1-eddf6130b7c6"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 5, 15, 59, 58, 888, DateTimeKind.Local).AddTicks(7740), new DateTime(2026, 11, 5, 15, 59, 58, 888, DateTimeKind.Local).AddTicks(7742) });

            migrationBuilder.UpdateData(
                table: "Software",
                keyColumn: "Id",
                keyValue: new Guid("5a1ce126-c974-4e90-9f49-c9564c9491d4"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 5, 15, 59, 58, 888, DateTimeKind.Local).AddTicks(7734), new DateTime(2026, 11, 5, 15, 59, 58, 888, DateTimeKind.Local).AddTicks(7737) });

            migrationBuilder.UpdateData(
                table: "SoftwareVersion",
                keyColumn: "Id",
                keyValue: new Guid("227ed8b6-1ec5-4212-bd07-c56cf1f761a3"),
                columns: new[] { "CreatedAt", "ReleaseNotePath" },
                values: new object[] { new DateTime(2026, 11, 5, 15, 59, 58, 889, DateTimeKind.Local).AddTicks(111), "file/software2/v2-0-1/releasenote.md" });

            migrationBuilder.UpdateData(
                table: "SoftwareVersion",
                keyColumn: "Id",
                keyValue: new Guid("51a98b8b-fc66-4e37-9f2b-490452a40cfa"),
                columns: new[] { "CreatedAt", "ReleaseNotePath" },
                values: new object[] { new DateTime(2026, 11, 5, 15, 59, 58, 888, DateTimeKind.Local).AddTicks(9726), "file/software1/v1-0-3/releasenote.md" });

            migrationBuilder.UpdateData(
                table: "SoftwareVersion",
                keyColumn: "Id",
                keyValue: new Guid("ca7ed936-f26d-4415-b346-310115477482"),
                columns: new[] { "CreatedAt", "ReleaseNotePath" },
                values: new object[] { new DateTime(2026, 11, 5, 15, 59, 58, 889, DateTimeKind.Local).AddTicks(116), "file/software3/v0-1-0/releasenote.md" });

            migrationBuilder.UpdateData(
                table: "VersionFile",
                keyColumn: "Id",
                keyValue: new Guid("2ed617b3-0d2f-419c-86c4-1e49cfb7cb62"),
                columns: new[] { "CheckSumPath", "FilePath" },
                values: new object[] { "file/software1/v1-0-3/checksum.txt", "file/software1/v1-0-3/test.txt" });

            migrationBuilder.UpdateData(
                table: "VersionFile",
                keyColumn: "Id",
                keyValue: new Guid("36bdcac3-c96a-4e73-914a-1815afdcbdcc"),
                columns: new[] { "CheckSumPath", "FilePath" },
                values: new object[] { "file/software3/v0-1-0/checksum.txt", "file/software3/v0-1-0/test3.txt" });

            migrationBuilder.UpdateData(
                table: "VersionFile",
                keyColumn: "Id",
                keyValue: new Guid("6ca48e77-ea58-4436-909f-07716e42e8fe"),
                columns: new[] { "CheckSumPath", "FilePath" },
                values: new object[] { "file/software2/v2-0-1/checksum.txt", "file/software2/v2-0-1/test2.txt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CheckSumPath",
                table: "VersionFile",
                newName: "CheckSum");

            migrationBuilder.UpdateData(
                table: "Software",
                keyColumn: "Id",
                keyValue: new Guid("237bfa93-2625-4651-b227-01e15c3da197"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 5, 14, 46, 22, 992, DateTimeKind.Local).AddTicks(9800), new DateTime(2026, 11, 5, 14, 46, 22, 999, DateTimeKind.Local).AddTicks(3432) });

            migrationBuilder.UpdateData(
                table: "Software",
                keyColumn: "Id",
                keyValue: new Guid("5903b9ff-8488-4794-b2e1-eddf6130b7c6"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 5, 14, 46, 22, 999, DateTimeKind.Local).AddTicks(4087), new DateTime(2026, 11, 5, 14, 46, 22, 999, DateTimeKind.Local).AddTicks(4088) });

            migrationBuilder.UpdateData(
                table: "Software",
                keyColumn: "Id",
                keyValue: new Guid("5a1ce126-c974-4e90-9f49-c9564c9491d4"),
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 11, 5, 14, 46, 22, 999, DateTimeKind.Local).AddTicks(4082), new DateTime(2026, 11, 5, 14, 46, 22, 999, DateTimeKind.Local).AddTicks(4084) });

            migrationBuilder.UpdateData(
                table: "SoftwareVersion",
                keyColumn: "Id",
                keyValue: new Guid("227ed8b6-1ec5-4212-bd07-c56cf1f761a3"),
                columns: new[] { "CreatedAt", "ReleaseNotePath" },
                values: new object[] { new DateTime(2026, 11, 5, 14, 46, 22, 999, DateTimeKind.Local).AddTicks(6058), "./Software2/ReleaseNote.md" });

            migrationBuilder.UpdateData(
                table: "SoftwareVersion",
                keyColumn: "Id",
                keyValue: new Guid("51a98b8b-fc66-4e37-9f2b-490452a40cfa"),
                columns: new[] { "CreatedAt", "ReleaseNotePath" },
                values: new object[] { new DateTime(2026, 11, 5, 14, 46, 22, 999, DateTimeKind.Local).AddTicks(5730), "./Software1/ReleaseNote.md" });

            migrationBuilder.UpdateData(
                table: "SoftwareVersion",
                keyColumn: "Id",
                keyValue: new Guid("ca7ed936-f26d-4415-b346-310115477482"),
                columns: new[] { "CreatedAt", "ReleaseNotePath" },
                values: new object[] { new DateTime(2026, 11, 5, 14, 46, 22, 999, DateTimeKind.Local).AddTicks(6062), "./Software3/ReleaseNote.md" });

            migrationBuilder.UpdateData(
                table: "VersionFile",
                keyColumn: "Id",
                keyValue: new Guid("2ed617b3-0d2f-419c-86c4-1e49cfb7cb62"),
                columns: new[] { "CheckSum", "FilePath" },
                values: new object[] { "jwbcehijnwebvcguhbiquowvbcuwi", "./file/test.txt" });

            migrationBuilder.UpdateData(
                table: "VersionFile",
                keyColumn: "Id",
                keyValue: new Guid("36bdcac3-c96a-4e73-914a-1815afdcbdcc"),
                columns: new[] { "CheckSum", "FilePath" },
                values: new object[] { "owchciuowhciucwobwic", "./file/test3.txt" });

            migrationBuilder.UpdateData(
                table: "VersionFile",
                keyColumn: "Id",
                keyValue: new Guid("6ca48e77-ea58-4436-909f-07716e42e8fe"),
                columns: new[] { "CheckSum", "FilePath" },
                values: new object[] { "woncuiow0ocbiuowbuivcowbuciobwo", "./file/test2.txt" });
        }
    }
}
