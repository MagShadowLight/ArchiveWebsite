using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ArchiveWebsite_Server.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Category",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    ParentCategoryId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Software",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Slug = table.Column<string>(type: "TEXT", nullable: false),
                    ShortDescription = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    SourceCodeURL = table.Column<string>(type: "TEXT", nullable: false),
                    License = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Software", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Screenshot",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    SoftwareId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Path = table.Column<string>(type: "TEXT", nullable: false),
                    Alt = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Screenshot", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Screenshot_Software_SoftwareId",
                        column: x => x.SoftwareId,
                        principalTable: "Software",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SoftwareCategory",
                columns: table => new
                {
                    SoftwareId = table.Column<Guid>(type: "TEXT", nullable: false),
                    CategoryId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SoftwareCategory", x => new { x.SoftwareId, x.CategoryId });
                    table.ForeignKey(
                        name: "FK_SoftwareCategory_Category_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SoftwareCategory_Software_SoftwareId",
                        column: x => x.SoftwareId,
                        principalTable: "Software",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SoftwareVersion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    VersionNumber = table.Column<string>(type: "TEXT", nullable: false),
                    ReleaseNotePath = table.Column<string>(type: "TEXT", nullable: false),
                    ReleaseDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    SoftwareId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SoftwareVersion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SoftwareVersion_Software_SoftwareId",
                        column: x => x.SoftwareId,
                        principalTable: "Software",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VersionFile",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    FileName = table.Column<string>(type: "TEXT", nullable: false),
                    FilePath = table.Column<string>(type: "TEXT", nullable: false),
                    FileSize = table.Column<long>(type: "INTEGER", nullable: false),
                    CheckSum = table.Column<string>(type: "TEXT", nullable: false),
                    Platform = table.Column<int>(type: "INTEGER", nullable: false),
                    SoftwareVersionsId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VersionFile", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VersionFile_SoftwareVersion_SoftwareVersionsId",
                        column: x => x.SoftwareVersionsId,
                        principalTable: "SoftwareVersion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Category",
                columns: new[] { "Id", "Description", "Name", "ParentCategoryId" },
                values: new object[,]
                {
                    { new Guid("2d5b3540-16ad-45b1-9dd0-59d75933730f"), "Description of Category2", "Category2", new Guid("00000000-0000-0000-0000-000000000000") },
                    { new Guid("858b8131-d426-486b-8d5b-f8c7feb348f5"), "Description of Category3", "Category3", new Guid("00000000-0000-0000-0000-000000000000") },
                    { new Guid("e0e98c65-16de-4f2d-b2d8-731266f0d2d5"), "Description of Category1", "Category1", new Guid("00000000-0000-0000-0000-000000000000") }
                });

            migrationBuilder.InsertData(
                table: "Software",
                columns: new[] { "Id", "CreatedAt", "Description", "License", "Name", "ShortDescription", "Slug", "SourceCodeURL", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("237bfa93-2625-4651-b227-01e15c3da197"), new DateTime(2026, 11, 1, 13, 47, 1, 816, DateTimeKind.Local).AddTicks(2832), "Description for Software1", "MIT", "Software1", "Short description for Software1", "software1", "https://www.github.com/MagShadowLight/Software1", new DateTime(2026, 11, 1, 13, 47, 1, 823, DateTimeKind.Local).AddTicks(6481) },
                    { new Guid("5903b9ff-8488-4794-b2e1-eddf6130b7c6"), new DateTime(2026, 11, 1, 13, 47, 1, 823, DateTimeKind.Local).AddTicks(7424), "Description for Software3", "MIT", "Software3", "Short description for Software3", "software3", "https://www.github.com/MagShadowLight/Software3", new DateTime(2026, 11, 1, 13, 47, 1, 823, DateTimeKind.Local).AddTicks(7425) },
                    { new Guid("5a1ce126-c974-4e90-9f49-c9564c9491d4"), new DateTime(2026, 11, 1, 13, 47, 1, 823, DateTimeKind.Local).AddTicks(7417), "Description for Software2", "MIT", "Software2", "Short description for Software2", "software2", "https://www.github.com/MagShadowLight/Software2", new DateTime(2026, 11, 1, 13, 47, 1, 823, DateTimeKind.Local).AddTicks(7421) }
                });

            migrationBuilder.InsertData(
                table: "Screenshot",
                columns: new[] { "Id", "Alt", "Path", "SoftwareId" },
                values: new object[,]
                {
                    { new Guid("5b131ef2-cf3d-47ba-a2e0-207eb4d800da"), "Software3 Screenshot", "./Software3.png", new Guid("5903b9ff-8488-4794-b2e1-eddf6130b7c6") },
                    { new Guid("a19291ba-0934-46f4-b7f0-162a643ce382"), "Software2 Screenshot", "./Software2.png", new Guid("5a1ce126-c974-4e90-9f49-c9564c9491d4") },
                    { new Guid("f319b968-8568-4644-99a1-64efebff646a"), "Software1 Screenshot", "./Software1.png", new Guid("237bfa93-2625-4651-b227-01e15c3da197") }
                });

            migrationBuilder.InsertData(
                table: "SoftwareCategory",
                columns: new[] { "CategoryId", "SoftwareId" },
                values: new object[,]
                {
                    { new Guid("e0e98c65-16de-4f2d-b2d8-731266f0d2d5"), new Guid("237bfa93-2625-4651-b227-01e15c3da197") },
                    { new Guid("858b8131-d426-486b-8d5b-f8c7feb348f5"), new Guid("5903b9ff-8488-4794-b2e1-eddf6130b7c6") },
                    { new Guid("2d5b3540-16ad-45b1-9dd0-59d75933730f"), new Guid("5a1ce126-c974-4e90-9f49-c9564c9491d4") }
                });

            migrationBuilder.InsertData(
                table: "SoftwareVersion",
                columns: new[] { "Id", "CreatedAt", "ReleaseDate", "ReleaseNotePath", "SoftwareId", "VersionNumber" },
                values: new object[,]
                {
                    { new Guid("227ed8b6-1ec5-4212-bd07-c56cf1f761a3"), new DateTime(2026, 11, 1, 13, 47, 1, 824, DateTimeKind.Local).AddTicks(65), new DateTime(2025, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "./Software2/ReleaseNote.md", new Guid("5a1ce126-c974-4e90-9f49-c9564c9491d4"), "2.0.1" },
                    { new Guid("51a98b8b-fc66-4e37-9f2b-490452a40cfa"), new DateTime(2026, 11, 1, 13, 47, 1, 823, DateTimeKind.Local).AddTicks(9671), new DateTime(2026, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "./Software1/ReleaseNote.md", new Guid("237bfa93-2625-4651-b227-01e15c3da197"), "1.0.3" },
                    { new Guid("ca7ed936-f26d-4415-b346-310115477482"), new DateTime(2026, 11, 1, 13, 47, 1, 824, DateTimeKind.Local).AddTicks(70), new DateTime(2026, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "./Software3/ReleaseNote.md", new Guid("5903b9ff-8488-4794-b2e1-eddf6130b7c6"), "0.1.0" }
                });

            migrationBuilder.InsertData(
                table: "VersionFile",
                columns: new[] { "Id", "CheckSum", "FileName", "FilePath", "FileSize", "Platform", "SoftwareVersionsId" },
                values: new object[,]
                {
                    { new Guid("2ed617b3-0d2f-419c-86c4-1e49cfb7cb62"), "jwbcehijnwebvcguhbiquowvbcuwi", "test.txt", "./file/test.txt", 100L, 1, new Guid("51a98b8b-fc66-4e37-9f2b-490452a40cfa") },
                    { new Guid("36bdcac3-c96a-4e73-914a-1815afdcbdcc"), "owchciuowhciucwobwic", "test3.txt", "./file/test3.txt", 100L, 3, new Guid("ca7ed936-f26d-4415-b346-310115477482") },
                    { new Guid("6ca48e77-ea58-4436-909f-07716e42e8fe"), "woncuiow0ocbiuowbuivcowbuciobwo", "test2.txt", "./file/test2.txt", 500L, 0, new Guid("227ed8b6-1ec5-4212-bd07-c56cf1f761a3") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Screenshot_SoftwareId",
                table: "Screenshot",
                column: "SoftwareId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SoftwareCategory_CategoryId",
                table: "SoftwareCategory",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_SoftwareVersion_SoftwareId",
                table: "SoftwareVersion",
                column: "SoftwareId");

            migrationBuilder.CreateIndex(
                name: "IX_VersionFile_SoftwareVersionsId",
                table: "VersionFile",
                column: "SoftwareVersionsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Screenshot");

            migrationBuilder.DropTable(
                name: "SoftwareCategory");

            migrationBuilder.DropTable(
                name: "VersionFile");

            migrationBuilder.DropTable(
                name: "Category");

            migrationBuilder.DropTable(
                name: "SoftwareVersion");

            migrationBuilder.DropTable(
                name: "Software");
        }
    }
}
