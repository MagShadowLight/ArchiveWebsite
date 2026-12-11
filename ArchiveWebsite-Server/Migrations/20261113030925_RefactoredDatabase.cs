using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArchiveWebsite_Server.Migrations
{
    /// <inheritdoc />
    public partial class RefactoredDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VersionFile_SoftwareVersion_SoftwareVersionsId",
                table: "VersionFile");

            migrationBuilder.RenameColumn(
                name: "SoftwareVersionsId",
                table: "VersionFile",
                newName: "SoftwareVersionId");

            migrationBuilder.RenameIndex(
                name: "IX_VersionFile_SoftwareVersionsId",
                table: "VersionFile",
                newName: "IX_VersionFile_SoftwareVersionId");

            migrationBuilder.RenameColumn(
                name: "SourceCodeURL",
                table: "Software",
                newName: "SourceCodeUrl");

            migrationBuilder.CreateIndex(
                name: "IX_Category_ParentCategoryId",
                table: "Category",
                column: "ParentCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Category_Category_ParentCategoryId",
                table: "Category",
                column: "ParentCategoryId",
                principalTable: "Category",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VersionFile_SoftwareVersion_SoftwareVersionId",
                table: "VersionFile",
                column: "SoftwareVersionId",
                principalTable: "SoftwareVersion",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Category_Category_ParentCategoryId",
                table: "Category");

            migrationBuilder.DropForeignKey(
                name: "FK_VersionFile_SoftwareVersion_SoftwareVersionId",
                table: "VersionFile");

            migrationBuilder.DropIndex(
                name: "IX_Category_ParentCategoryId",
                table: "Category");

            migrationBuilder.RenameColumn(
                name: "SoftwareVersionId",
                table: "VersionFile",
                newName: "SoftwareVersionsId");

            migrationBuilder.RenameIndex(
                name: "IX_VersionFile_SoftwareVersionId",
                table: "VersionFile",
                newName: "IX_VersionFile_SoftwareVersionsId");

            migrationBuilder.RenameColumn(
                name: "SourceCodeUrl",
                table: "Software",
                newName: "SourceCodeURL");

            migrationBuilder.AddForeignKey(
                name: "FK_VersionFile_SoftwareVersion_SoftwareVersionsId",
                table: "VersionFile",
                column: "SoftwareVersionsId",
                principalTable: "SoftwareVersion",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
